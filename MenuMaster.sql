-- Run this script after connecting to the PostgreSQL database you want to use.
-- Quoted identifiers match EF Core's default table and column naming.
-- Guid properties use uuid; TimeSpan properties use interval.

CREATE TABLE "UserTypes" (
	"Id" UUID PRIMARY KEY,
	"Name" TEXT NOT NULL
);

CREATE TABLE "Contacts" (
	"Id" UUID PRIMARY KEY,
	"Email" TEXT NOT NULL,
	"Phone" TEXT NOT NULL,
	"Address" TEXT NOT NULL
);

CREATE TABLE "Users" (
	"Id" UUID PRIMARY KEY,
	"UserTypeId" UUID NOT NULL REFERENCES "UserTypes" ("Id"),
	"ContactId" UUID NOT NULL REFERENCES "Contacts" ("Id"),
	"Name" TEXT NOT NULL,
	"Img" TEXT NOT NULL,
	"UserName" TEXT NOT NULL,
	"PasswordHash" TEXT NOT NULL,
	"IsActive" BOOLEAN NOT NULL,
	"CreatedAt" INTERVAL NOT NULL
);

CREATE TABLE "Tables" (
	"Id" UUID PRIMARY KEY,
	"Number" INTEGER NOT NULL,
	"Capacity" INTEGER NOT NULL,
	"Status" TEXT NOT NULL
);

CREATE TABLE "MenuTypes" (
	"Id" UUID PRIMARY KEY,
	"Name" TEXT NOT NULL,
	"DisplayOrder" INTEGER NOT NULL
);

CREATE TABLE "Inventary" (
	"Id" UUID PRIMARY KEY,
	"Name" TEXT NOT NULL,
	"Description" TEXT NOT NULL,
	"UnitMeasure" TEXT NOT NULL,
	"Stock" NUMERIC NOT NULL,
	"MminStock" NUMERIC NOT NULL,
	"IsActivate" BOOLEAN NOT NULL,
	"UpdatedAt" INTERVAL NOT NULL
);

CREATE TABLE "Menu" (
	"Id" UUID PRIMARY KEY,
	"MenuTypeId" UUID REFERENCES "MenuTypes" ("Id"),
	"Name" TEXT NOT NULL,
	"Img" TEXT,
	"Description" TEXT NOT NULL,
	"Price" NUMERIC NOT NULL,
	"IsAvaliable" BOOLEAN NOT NULL
);

CREATE TABLE "MenuIngredients" (
	"Id" UUID PRIMARY KEY,
	"MenuId" UUID REFERENCES "Menu" ("Id"),
	"InventaryId" UUID REFERENCES "Inventary" ("Id"),
	"QuantityRequired" NUMERIC NOT NULL
);

CREATE TABLE "Orders" (
	"Id" UUID PRIMARY KEY,
	"TableID" UUID REFERENCES "Tables" ("Id"),
	"WaiterID" UUID REFERENCES "Users" ("Id"),
	"Status" TEXT NOT NULL,
	"TimeSpan" INTERVAL NOT NULL
);

CREATE TABLE "OrderDetails" (
	"Id" UUID PRIMARY KEY,
	"OrderId" UUID REFERENCES "Orders" ("Id"),
	"MenuId" UUID REFERENCES "Menu" ("Id"),
	"Quantity" INTEGER NOT NULL,
	"UnitPrice" INTEGER NOT NULL,
	"Notes" TEXT NOT NULL,
	"KitchenStatus" TEXT NOT NULL
);

CREATE TABLE "Bills" (
	"Id" UUID PRIMARY KEY,
	"OrderIde" UUID REFERENCES "Orders" ("Id"),
	"CashierId" UUID REFERENCES "Users" ("Id"),
	"Subtotal" NUMERIC NOT NULL,
	"Tax" NUMERIC NOT NULL,
	"Tip" NUMERIC NOT NULL,
	"Total" NUMERIC NOT NULL,
	"PaymentMethod" TEXT NOT NULL,
	"PaidAt" INTERVAL NOT NULL
);

CREATE TABLE "BillDetails" (
	"Id" UUID PRIMARY KEY,
	"BillId" UUID REFERENCES "Bills" ("Id"),
	"MenuId" UUID REFERENCES "Menu" ("Id"),
	"Quantity" INTEGER NOT NULL,
	"UnitPrice" NUMERIC NOT NULL,
	"LineTotal" NUMERIC NOT NULL
);

CREATE INDEX "IX_Users_UserTypeId" ON "Users" ("UserTypeId");
CREATE INDEX "IX_Users_ContactId" ON "Users" ("ContactId");
CREATE INDEX "IX_Menu_MenuTypeId" ON "Menu" ("MenuTypeId");
CREATE INDEX "IX_MenuIngredients_MenuId" ON "MenuIngredients" ("MenuId");
CREATE INDEX "IX_MenuIngredients_InventaryId" ON "MenuIngredients" ("InventaryId");
CREATE INDEX "IX_Orders_TableID" ON "Orders" ("TableID");
CREATE INDEX "IX_Orders_WaiterID" ON "Orders" ("WaiterID");
CREATE INDEX "IX_OrderDetails_OrderId" ON "OrderDetails" ("OrderId");
CREATE INDEX "IX_OrderDetails_MenuId" ON "OrderDetails" ("MenuId");
CREATE INDEX "IX_Bills_OrderIde" ON "Bills" ("OrderIde");
CREATE INDEX "IX_Bills_CashierId" ON "Bills" ("CashierId");
CREATE INDEX "IX_BillDetails_BillId" ON "BillDetails" ("BillId");
CREATE INDEX "IX_BillDetails_MenuId" ON "BillDetails" ("MenuId");

-- Generate UUIDs for inserts that do not provide an Id.
CREATE OR REPLACE FUNCTION fn_set_entity_id()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    NEW."Id" := COALESCE(NEW."Id", gen_random_uuid());
    RETURN NEW;
END;
$$;

DO $$
DECLARE
    table_name text;
BEGIN
    FOREACH table_name IN ARRAY ARRAY[
        'UserTypes', 'Contacts', 'Users', 'Tables', 'MenuTypes', 'Inventary',
        'Menu', 'MenuIngredients', 'Orders', 'OrderDetails', 'Bills', 'BillDetails'
    ]
    LOOP
        EXECUTE format(
            'CREATE TRIGGER set_entity_id_before_insert BEFORE INSERT ON %I FOR EACH ROW EXECUTE FUNCTION fn_set_entity_id()',
            table_name
        );
    END LOOP;
END;
$$;

-- Keep the bill total consistent with its subtotal, tax, and tip.
CREATE OR REPLACE FUNCTION fn_set_bill_total()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    NEW."Total" := NEW."Subtotal" + NEW."Tax" + NEW."Tip";
    RETURN NEW;
END;
$$;

CREATE TRIGGER set_bill_total_before_write
BEFORE INSERT OR UPDATE OF "Subtotal", "Tax", "Tip" ON "Bills"
FOR EACH ROW
EXECUTE FUNCTION fn_set_bill_total();

-- Calculate each line and refresh affected bill totals when details change.
CREATE OR REPLACE FUNCTION fn_calculate_bill_line_total()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    IF NEW."Quantity" <= 0 THEN
        RAISE EXCEPTION 'Bill detail quantity must be greater than zero';
    END IF;

    IF NEW."UnitPrice" < 0 THEN
        RAISE EXCEPTION 'Bill detail unit price cannot be negative';
    END IF;

    NEW."LineTotal" := NEW."Quantity" * NEW."UnitPrice";
    RETURN NEW;
END;
$$;

CREATE TRIGGER calculate_bill_line_total_before_write
BEFORE INSERT OR UPDATE OF "Quantity", "UnitPrice" ON "BillDetails"
FOR EACH ROW
EXECUTE FUNCTION fn_calculate_bill_line_total();

CREATE OR REPLACE FUNCTION fn_refresh_bill_totals(p_bill_id uuid)
RETURNS void
LANGUAGE plpgsql
AS $$
DECLARE
    calculated_subtotal numeric;
BEGIN
    IF p_bill_id IS NULL THEN
        RETURN;
    END IF;

    SELECT COALESCE(SUM("LineTotal"), 0)
    INTO calculated_subtotal
    FROM "BillDetails"
    WHERE "BillId" = p_bill_id;

    UPDATE "Bills"
    SET "Subtotal" = calculated_subtotal
    WHERE "Id" = p_bill_id;
END;
$$;

CREATE OR REPLACE FUNCTION fn_refresh_bill_after_detail_change()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    IF TG_OP IN ('UPDATE', 'DELETE') THEN
        PERFORM fn_refresh_bill_totals(OLD."BillId");
    END IF;

    IF TG_OP IN ('INSERT', 'UPDATE') THEN
        PERFORM fn_refresh_bill_totals(NEW."BillId");
    END IF;

    RETURN NULL;
END;
$$;

CREATE TRIGGER refresh_bill_after_detail_change
AFTER INSERT OR UPDATE OR DELETE ON "BillDetails"
FOR EACH ROW
EXECUTE FUNCTION fn_refresh_bill_after_detail_change();

-- Write procedures; use SELECT * FROM the read functions below for result sets.
CREATE OR REPLACE PROCEDURE sp_create_user(
    IN p_id uuid,
    IN p_user_type_id uuid,
    IN p_contact_id uuid,
    IN p_name text,
    IN p_img text,
    IN p_username text,
    IN p_password_hash text,
    IN p_is_active boolean,
    IN p_created_at interval
)
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO "Users" (
        "Id", "UserTypeId", "ContactId", "Name", "Img", "UserName",
        "PasswordHash", "IsActive", "CreatedAt"
    ) VALUES (
        p_id, p_user_type_id, p_contact_id, p_name, p_img, p_username,
        p_password_hash, p_is_active, p_created_at
    );
END;
$$;

CREATE OR REPLACE PROCEDURE sp_deactivate_user(IN p_user_id uuid)
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE "Users" SET "IsActive" = false WHERE "Id" = p_user_id;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'User % was not found', p_user_id;
    END IF;
END;
$$;

CREATE OR REPLACE PROCEDURE sp_set_menu_availability(
    IN p_menu_id uuid,
    IN p_is_available boolean
)
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE "Menu" SET "IsAvaliable" = p_is_available WHERE "Id" = p_menu_id;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'Menu % was not found', p_menu_id;
    END IF;
END;
$$;

CREATE OR REPLACE PROCEDURE sp_create_order(
    IN p_id uuid,
    IN p_table_id uuid,
    IN p_waiter_id uuid,
    IN p_status text,
    IN p_time_span interval
)
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO "Orders" ("Id", "TableID", "WaiterID", "Status", "TimeSpan")
    VALUES (p_id, p_table_id, p_waiter_id, p_status, p_time_span);
END;
$$;

CREATE OR REPLACE PROCEDURE sp_add_order_detail(
    IN p_id uuid,
    IN p_order_id uuid,
    IN p_menu_id uuid,
    IN p_quantity integer,
    IN p_unit_price integer,
    IN p_notes text,
    IN p_kitchen_status text
)
LANGUAGE plpgsql
AS $$
BEGIN
    IF p_quantity <= 0 THEN
        RAISE EXCEPTION 'Order detail quantity must be greater than zero';
    END IF;

    INSERT INTO "OrderDetails" (
        "Id", "OrderId", "MenuId", "Quantity", "UnitPrice", "Notes", "KitchenStatus"
    ) VALUES (
        p_id, p_order_id, p_menu_id, p_quantity, p_unit_price, p_notes, p_kitchen_status
    );
END;
$$;

CREATE OR REPLACE PROCEDURE sp_update_order_status(
    IN p_order_id uuid,
    IN p_status text
)
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE "Orders" SET "Status" = p_status WHERE "Id" = p_order_id;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'Order % was not found', p_order_id;
    END IF;
END;
$$;

CREATE OR REPLACE PROCEDURE sp_create_bill(
    IN p_id uuid,
    IN p_order_id uuid,
    IN p_cashier_id uuid,
    IN p_subtotal numeric,
    IN p_tax numeric,
    IN p_tip numeric,
    IN p_payment_method text,
    IN p_paid_at interval
)
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO "Bills" (
        "Id", "OrderIde", "CashierId", "Subtotal", "Tax", "Tip", "Total",
        "PaymentMethod", "PaidAt"
    ) VALUES (
        p_id, p_order_id, p_cashier_id, p_subtotal, p_tax, p_tip,
        p_subtotal + p_tax + p_tip, p_payment_method, p_paid_at
    );
END;
$$;

CREATE OR REPLACE PROCEDURE sp_add_bill_detail(
    IN p_id uuid,
    IN p_bill_id uuid,
    IN p_menu_id uuid,
    IN p_quantity integer,
    IN p_unit_price numeric
)
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO "BillDetails" (
        "Id", "BillId", "MenuId", "Quantity", "UnitPrice", "LineTotal"
    ) VALUES (
        p_id, p_bill_id, p_menu_id, p_quantity, p_unit_price,
        p_quantity * p_unit_price
    );
END;
$$;

-- Read functions return rows directly to the caller.
CREATE OR REPLACE FUNCTION fn_get_user_by_username(p_username text)
RETURNS SETOF "Users"
LANGUAGE sql
STABLE
AS $$
    SELECT * FROM "Users" WHERE "UserName" = p_username;
$$;

CREATE OR REPLACE FUNCTION fn_get_available_menu()
RETURNS SETOF "Menu"
LANGUAGE sql
STABLE
AS $$
    SELECT * FROM "Menu" WHERE "IsAvaliable" = true;
$$;

CREATE OR REPLACE FUNCTION fn_get_order_by_status(p_status text)
RETURNS SETOF "Orders"
LANGUAGE sql
STABLE
AS $$
    SELECT * FROM "Orders" WHERE "Status" = p_status;
$$;

CREATE OR REPLACE FUNCTION fn_get_order_details(p_order_id uuid)
RETURNS SETOF "OrderDetails"
LANGUAGE sql
STABLE
AS $$
    SELECT * FROM "OrderDetails" WHERE "OrderId" = p_order_id;
$$;

CREATE OR REPLACE FUNCTION fn_get_user_by_id(p_user_id uuid)
RETURNS SETOF "Users"
LANGUAGE sql
STABLE
AS $$
    SELECT * FROM "Users" WHERE "Id" = p_user_id;
$$;

CREATE OR REPLACE FUNCTION fn_get_user_type_by_username(p_username text)
RETURNS SETOF "UserTypes"
LANGUAGE sql
STABLE
AS $$
    SELECT user_type.*
    FROM "UserTypes" AS user_type
    JOIN "Users" AS app_user ON app_user."UserTypeId" = user_type."Id"
    WHERE app_user."UserName" = p_username;
$$;

CREATE OR REPLACE FUNCTION fn_get_contact_by_username(p_username text)
RETURNS SETOF "Contacts"
LANGUAGE sql
STABLE
AS $$
    SELECT contact.*
    FROM "Contacts" AS contact
    JOIN "Users" AS app_user ON app_user."ContactId" = contact."Id"
    WHERE app_user."UserName" = p_username;
$$;

CREATE OR REPLACE FUNCTION fn_get_all_staff()
RETURNS SETOF "Users"
LANGUAGE sql
STABLE
AS $$
    SELECT app_user.*
    FROM "Users" AS app_user
    JOIN "UserTypes" AS user_type ON user_type."Id" = app_user."UserTypeId"
    WHERE app_user."IsActive" = true AND lower(user_type."Name") <> 'admin'
    ORDER BY app_user."Name";
$$;

CREATE OR REPLACE PROCEDURE sp_update_user(
    IN p_id uuid,
    IN p_user_type_id uuid,
    IN p_contact_id uuid,
    IN p_name text,
    IN p_img text,
    IN p_username text,
    IN p_password_hash text,
    IN p_is_active boolean,
    IN p_created_at interval
)
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE "Users"
    SET "UserTypeId" = p_user_type_id,
        "ContactId" = p_contact_id,
        "Name" = p_name,
        "Img" = p_img,
        "UserName" = p_username,
        "PasswordHash" = p_password_hash,
        "IsActive" = p_is_active,
        "CreatedAt" = p_created_at
    WHERE "Id" = p_id;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'User % was not found', p_id;
    END IF;
END;
$$;

CREATE OR REPLACE FUNCTION fn_get_menu_types()
RETURNS SETOF "MenuTypes"
LANGUAGE sql
STABLE
AS $$
    SELECT * FROM "MenuTypes" ORDER BY "DisplayOrder";
$$;

CREATE OR REPLACE PROCEDURE sp_update_menu_type(
    IN p_id uuid,
    IN p_name text,
    IN p_display_order integer
)
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE "MenuTypes"
    SET "Name" = p_name, "DisplayOrder" = p_display_order
    WHERE "Id" = p_id;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Menu type % was not found', p_id;
    END IF;
END;
$$;

CREATE OR REPLACE PROCEDURE sp_update_menu(
    IN p_id uuid,
    IN p_menu_type_id uuid,
    IN p_name text,
    IN p_img text,
    IN p_description text,
    IN p_price numeric,
    IN p_is_available boolean
)
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE "Menu"
    SET "MenuTypeId" = p_menu_type_id,
        "Name" = p_name,
        "Img" = p_img,
        "Description" = p_description,
        "Price" = p_price,
        "IsAvaliable" = p_is_available
    WHERE "Id" = p_id;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Menu % was not found', p_id;
    END IF;
END;
$$;

CREATE OR REPLACE FUNCTION fn_get_active_inventory()
RETURNS SETOF "Inventary"
LANGUAGE sql
STABLE
AS $$
    SELECT * FROM "Inventary" WHERE "IsActivate" = true ORDER BY "Name";
$$;

CREATE OR REPLACE FUNCTION fn_get_inventory_by_name(p_name text)
RETURNS SETOF "Inventary"
LANGUAGE sql
STABLE
AS $$
    SELECT * FROM "Inventary" WHERE "Name" = p_name;
$$;

CREATE OR REPLACE FUNCTION fn_get_inventory_by_id(p_id uuid)
RETURNS SETOF "Inventary"
LANGUAGE sql
STABLE
AS $$
    SELECT * FROM "Inventary" WHERE "Id" = p_id;
$$;

CREATE OR REPLACE PROCEDURE sp_update_inventory(
    IN p_id uuid,
    IN p_name text,
    IN p_description text,
    IN p_unit_measure text,
    IN p_stock numeric,
    IN p_min_stock numeric,
    IN p_is_active boolean,
    IN p_updated_at interval
)
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE "Inventary"
    SET "Name" = p_name,
        "Description" = p_description,
        "UnitMeasure" = p_unit_measure,
        "Stock" = p_stock,
        "MminStock" = p_min_stock,
        "IsActivate" = p_is_active,
        "UpdatedAt" = p_updated_at
    WHERE "Id" = p_id;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Inventory item % was not found', p_id;
    END IF;
END;
$$;

CREATE OR REPLACE FUNCTION fn_get_tables()
RETURNS SETOF "Tables"
LANGUAGE sql
STABLE
AS $$
    SELECT * FROM "Tables" ORDER BY "Number";
$$;

CREATE OR REPLACE FUNCTION fn_get_table_by_id(p_table_id uuid)
RETURNS SETOF "Tables"
LANGUAGE sql
STABLE
AS $$
    SELECT * FROM "Tables" WHERE "Id" = p_table_id;
$$;

CREATE OR REPLACE PROCEDURE sp_create_table(
    IN p_id uuid,
    IN p_number integer,
    IN p_capacity integer,
    IN p_status text
)
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO "Tables" ("Id", "Number", "Capacity", "Status")
    VALUES (p_id, p_number, p_capacity, p_status);
END;
$$;

CREATE OR REPLACE PROCEDURE sp_delete_table(IN p_table_id uuid)
LANGUAGE plpgsql
AS $$
BEGIN
    DELETE FROM "Tables" WHERE "Id" = p_table_id;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'Table % was not found', p_table_id;
    END IF;
END;
$$;

CREATE OR REPLACE PROCEDURE sp_update_order(
    IN p_id uuid,
    IN p_table_id uuid,
    IN p_waiter_id uuid,
    IN p_status text,
    IN p_time_span interval
)
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE "Orders"
    SET "TableID" = p_table_id,
        "WaiterID" = p_waiter_id,
        "Status" = p_status,
        "TimeSpan" = p_time_span
    WHERE "Id" = p_id;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Order % was not found', p_id;
    END IF;
END;
$$;

CREATE OR REPLACE PROCEDURE sp_delete_order(IN p_order_id uuid)
LANGUAGE plpgsql
AS $$
BEGIN
    DELETE FROM "OrderDetails" WHERE "OrderId" = p_order_id;
    DELETE FROM "Orders" WHERE "Id" = p_order_id;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'Order % was not found', p_order_id;
    END IF;
END;
$$;

-- Invoice view: one row per bill, including its cashier and line items.
CREATE OR REPLACE VIEW vw_invoices AS
SELECT
    b."Id" AS bill_id,
    b."OrderIde" AS order_id,
    b."CashierId" AS cashier_id,
    u."Name" AS cashier_name,
    b."Subtotal" AS subtotal,
    b."Tax" AS tax,
    b."Tip" AS tip,
    b."Total" AS total,
    b."PaymentMethod" AS payment_method,
    b."PaidAt" AS paid_at,
    COALESCE(
        jsonb_agg(
            jsonb_build_object(
                'menuId', bd."MenuId",
                'quantity', bd."Quantity",
                'unitPrice', bd."UnitPrice",
                'lineTotal', bd."LineTotal"
            )
        ) FILTER (WHERE bd."Id" IS NOT NULL),
        '[]'::jsonb
    ) AS items
FROM "Bills" AS b
LEFT JOIN "Users" AS u ON u."Id" = b."CashierId"
LEFT JOIN "BillDetails" AS bd ON bd."BillId" = b."Id"
GROUP BY b."Id", b."OrderIde", b."CashierId", u."Name", b."Subtotal",
         b."Tax", b."Tip", b."Total", b."PaymentMethod", b."PaidAt";

-- Payment view: one row per bill/payment.
CREATE OR REPLACE VIEW vw_payments AS
SELECT
    b."Id" AS payment_id,
    b."Id" AS bill_id,
    b."OrderIde" AS order_id,
    b."CashierId" AS cashier_id,
    u."Name" AS cashier_name,
    b."PaymentMethod" AS payment_method,
    b."PaidAt" AS paid_at,
    b."Total" AS amount
FROM "Bills" AS b
LEFT JOIN "Users" AS u ON u."Id" = b."CashierId";
