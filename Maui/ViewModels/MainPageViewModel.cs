using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Maui.Controls;

namespace Maui.ViewModels;

public sealed class MainPageViewModel : INotifyPropertyChanged
{
    private readonly IUserUseCase _users;
    private readonly IMenuUseCase _menus;
    private readonly IInventaryUseCase _inventory;
    private readonly IOrderUseCase _orders;
    private readonly ITableUseCase _tables;
    private readonly IBillUseCase _bills;
    private readonly IPasswordHasher<Users> _passwordHasher;

    public MainPageViewModel(
        IUserUseCase users,
        IMenuUseCase menus,
        IInventaryUseCase inventory,
        IOrderUseCase orders,
        ITableUseCase tables,
        IBillUseCase bills,
        IPasswordHasher<Users> passwordHasher)
    {
        _users = users;
        _menus = menus;
        _inventory = inventory;
        _orders = orders;
        _tables = tables;
        _bills = bills;
        _passwordHasher = passwordHasher;

        LoginCommand = new Command(async () => await RunAsync(LoginAsync, value => LoginResult = value));
        LoadPaymentsCommand = new Command(async () => await RunAsync(LoadPaymentsAsync, value => BillResult = value));
        LoadStaffCommand = new Command(async () => await RunAsync(LoadStaffAsync, value => StaffStatus = value));
        CreateStaffCommand = new Command(async () => await RunAsync(CreateStaffAsync, value => StaffStatus = value));
        LoadMenuCommand = new Command(async () => await RunAsync(LoadMenuAsync, value => MenuStatus = value));
        SaveMenuCommand = new Command(async () => await RunAsync(SaveMenuAsync, value => MenuStatus = value));
        LoadInventoryCommand = new Command(async () => await RunAsync(LoadInventoryAsync, value => InventoryStatus = value));
        FindInventoryCommand = new Command(async () => await RunAsync(FindInventoryAsync, value => InventoryStatus = value));
        SaveInventoryCommand = new Command(async () => await RunAsync(SaveInventoryAsync, value => InventoryStatus = value));
        FindOrderCommand = new Command(async () => await RunAsync(FindOrderAsync, value => OrderStatusResult = value));
        UpdateOrderCommand = new Command(async () => await RunAsync(UpdateOrderAsync, value => OrderStatusResult = value));
        DeleteOrderCommand = new Command(async () => await RunAsync(DeleteOrderAsync, value => OrderStatusResult = value));
        CreateOrderCommand = new Command(async () => await RunAsync(CreateOrderAsync, value => OrderStatusResult = value));
        LoadOrderDetailsCommand = new Command(async () => await RunAsync(LoadOrderDetailsAsync, value => OrderDetailsResult = value));
        LoadTableCommand = new Command(async () => await RunAsync(LoadTableAsync, value => TableResult = value));
        CreateTableCommand = new Command(async () => await RunAsync(CreateTableAsync, value => TableResult = value));
        DeleteTableCommand = new Command(async () => await RunAsync(DeleteTableAsync, value => TableResult = value));
        FindBillCommand = new Command(async () => await RunAsync(FindBillAsync, value => BillResult = value));
        CreateBillCommand = new Command(async () => await RunAsync(CreateBillAsync, value => BillCreateResult = value));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<UserDto> Staff { get; } = [];
    public ObservableCollection<BillDto> Payments { get; } = [];

    public Command LoginCommand { get; }
    public Command LoadPaymentsCommand { get; }
    public Command LoadStaffCommand { get; }
    public Command CreateStaffCommand { get; }
    public Command LoadMenuCommand { get; }
    public Command SaveMenuCommand { get; }
    public Command LoadInventoryCommand { get; }
    public Command FindInventoryCommand { get; }
    public Command SaveInventoryCommand { get; }
    public Command FindOrderCommand { get; }
    public Command UpdateOrderCommand { get; }
    public Command DeleteOrderCommand { get; }
    public Command CreateOrderCommand { get; }
    public Command LoadOrderDetailsCommand { get; }
    public Command LoadTableCommand { get; }
    public Command CreateTableCommand { get; }
    public Command DeleteTableCommand { get; }
    public Command FindBillCommand { get; }
    public Command CreateBillCommand { get; }

    private string _loginUsername = string.Empty;
    public string LoginUsername { get => _loginUsername; set => SetProperty(ref _loginUsername, value); }
    private string _loginPassword = string.Empty;
    public string LoginPassword { get => _loginPassword; set => SetProperty(ref _loginPassword, value); }
    private string _loginResult = "Ingresa con tu cuenta del sistema.";
    public string LoginResult { get => _loginResult; set => SetProperty(ref _loginResult, value); }
    private bool _isAuthenticated;
    public bool IsAuthenticated { get => _isAuthenticated; set => SetProperty(ref _isAuthenticated, value); }

    private string _staffName = string.Empty;
    public string StaffName { get => _staffName; set => SetProperty(ref _staffName, value); }
    private string _staffUsername = string.Empty;
    public string StaffUsername { get => _staffUsername; set => SetProperty(ref _staffUsername, value); }
    private string _staffPassword = string.Empty;
    public string StaffPassword { get => _staffPassword; set => SetProperty(ref _staffPassword, value); }
    private string _staffUserTypeId = string.Empty;
    public string StaffUserTypeId { get => _staffUserTypeId; set => SetProperty(ref _staffUserTypeId, value); }
    private string _staffContactId = string.Empty;
    public string StaffContactId { get => _staffContactId; set => SetProperty(ref _staffContactId, value); }
    private string _staffStatus = string.Empty;
    public string StaffStatus { get => _staffStatus; set => SetProperty(ref _staffStatus, value); }

    private string _menuId = string.Empty;
    public string MenuId { get => _menuId; set => SetProperty(ref _menuId, value); }
    private string _menuName = string.Empty;
    public string MenuName { get => _menuName; set => SetProperty(ref _menuName, value); }
    private string _menuDescription = string.Empty;
    public string MenuDescription { get => _menuDescription; set => SetProperty(ref _menuDescription, value); }
    private string _menuPrice = string.Empty;
    public string MenuPrice { get => _menuPrice; set => SetProperty(ref _menuPrice, value); }
    private string _menuTypeId = string.Empty;
    public string MenuTypeId { get => _menuTypeId; set => SetProperty(ref _menuTypeId, value); }
    private string _menuImage = string.Empty;
    public string MenuImage { get => _menuImage; set => SetProperty(ref _menuImage, value); }
    private bool _menuAvailable;
    public bool MenuAvailable { get => _menuAvailable; set => SetProperty(ref _menuAvailable, value); }
    private string _menuStatus = string.Empty;
    public string MenuStatus { get => _menuStatus; set => SetProperty(ref _menuStatus, value); }

    private string _inventorySearchName = string.Empty;
    public string InventorySearchName { get => _inventorySearchName; set => SetProperty(ref _inventorySearchName, value); }
    private string _inventoryId = string.Empty;
    public string InventoryId { get => _inventoryId; set => SetProperty(ref _inventoryId, value); }
    private string _inventoryName = string.Empty;
    public string InventoryName { get => _inventoryName; set => SetProperty(ref _inventoryName, value); }
    private string _inventoryDescription = string.Empty;
    public string InventoryDescription { get => _inventoryDescription; set => SetProperty(ref _inventoryDescription, value); }
    private string _inventoryUnit = string.Empty;
    public string InventoryUnit { get => _inventoryUnit; set => SetProperty(ref _inventoryUnit, value); }
    private string _inventoryStock = string.Empty;
    public string InventoryStock { get => _inventoryStock; set => SetProperty(ref _inventoryStock, value); }
    private string _inventoryMinStock = string.Empty;
    public string InventoryMinStock { get => _inventoryMinStock; set => SetProperty(ref _inventoryMinStock, value); }
    private bool _inventoryActive;
    public bool InventoryActive { get => _inventoryActive; set => SetProperty(ref _inventoryActive, value); }
    private string _inventoryStatus = string.Empty;
    public string InventoryStatus { get => _inventoryStatus; set => SetProperty(ref _inventoryStatus, value); }

    private string _orderStatusSearch = string.Empty;
    public string OrderStatusSearch { get => _orderStatusSearch; set => SetProperty(ref _orderStatusSearch, value); }
    private string _orderId = string.Empty;
    public string OrderId { get => _orderId; set => SetProperty(ref _orderId, value); }
    private string _orderTableId = string.Empty;
    public string OrderTableId { get => _orderTableId; set => SetProperty(ref _orderTableId, value); }
    private string _orderWaiterId = string.Empty;
    public string OrderWaiterId { get => _orderWaiterId; set => SetProperty(ref _orderWaiterId, value); }
    private string _orderStatus = string.Empty;
    public string OrderStatus { get => _orderStatus; set => SetProperty(ref _orderStatus, value); }
    private string _orderElapsed = "00:00:00";
    public string OrderElapsed { get => _orderElapsed; set => SetProperty(ref _orderElapsed, value); }
    private string _orderMenuId = string.Empty;
    public string OrderMenuId { get => _orderMenuId; set => SetProperty(ref _orderMenuId, value); }
    private string _orderQuantity = "1";
    public string OrderQuantity { get => _orderQuantity; set => SetProperty(ref _orderQuantity, value); }
    private string _orderUnitPrice = string.Empty;
    public string OrderUnitPrice { get => _orderUnitPrice; set => SetProperty(ref _orderUnitPrice, value); }
    private string _orderNotes = string.Empty;
    public string OrderNotes { get => _orderNotes; set => SetProperty(ref _orderNotes, value); }
    private string _orderKitchenStatus = "Pendiente";
    public string OrderKitchenStatus { get => _orderKitchenStatus; set => SetProperty(ref _orderKitchenStatus, value); }
    private string _orderDetailsResult = string.Empty;
    public string OrderDetailsResult { get => _orderDetailsResult; set => SetProperty(ref _orderDetailsResult, value); }
    private string _orderStatusResult = string.Empty;
    public string OrderStatusResult { get => _orderStatusResult; set => SetProperty(ref _orderStatusResult, value); }

    private string _tableId = string.Empty;
    public string TableId { get => _tableId; set => SetProperty(ref _tableId, value); }
    private string _tableNumber = string.Empty;
    public string TableNumber { get => _tableNumber; set => SetProperty(ref _tableNumber, value); }
    private string _tableCapacity = string.Empty;
    public string TableCapacity { get => _tableCapacity; set => SetProperty(ref _tableCapacity, value); }
    private string _tableStatus = "Disponible";
    public string TableStatus { get => _tableStatus; set => SetProperty(ref _tableStatus, value); }
    private string _tableResult = string.Empty;
    public string TableResult { get => _tableResult; set => SetProperty(ref _tableResult, value); }

    private string _billSearchId = string.Empty;
    public string BillSearchId { get => _billSearchId; set => SetProperty(ref _billSearchId, value); }
    private string _billResult = string.Empty;
    public string BillResult { get => _billResult; set => SetProperty(ref _billResult, value); }
    private string _billOrderId = string.Empty;
    public string BillOrderId { get => _billOrderId; set => SetProperty(ref _billOrderId, value); }
    private string _billCashierId = string.Empty;
    public string BillCashierId { get => _billCashierId; set => SetProperty(ref _billCashierId, value); }
    private string _billTax = "0";
    public string BillTax { get => _billTax; set => SetProperty(ref _billTax, value); }
    private string _billTip = "0";
    public string BillTip { get => _billTip; set => SetProperty(ref _billTip, value); }
    private string _billPaymentMethod = "Efectivo";
    public string BillPaymentMethod { get => _billPaymentMethod; set => SetProperty(ref _billPaymentMethod, value); }
    private string _billMenuId = string.Empty;
    public string BillMenuId { get => _billMenuId; set => SetProperty(ref _billMenuId, value); }
    private string _billQuantity = "1";
    public string BillQuantity { get => _billQuantity; set => SetProperty(ref _billQuantity, value); }
    private string _billUnitPrice = string.Empty;
    public string BillUnitPrice { get => _billUnitPrice; set => SetProperty(ref _billUnitPrice, value); }
    private string _billCreateResult = string.Empty;
    public string BillCreateResult { get => _billCreateResult; set => SetProperty(ref _billCreateResult, value); }

    private async Task LoginAsync()
    {
        var response = await _users.HandleAsync(new userCommand(LoginUsername, LoginPassword));
        LoginResult = $"Bienvenido, {response.name} ({response.role}).";
        IsAuthenticated = true;
        LoginPassword = string.Empty;
    }

    private async Task LoadPaymentsAsync()
    {
        var payments = await _bills.GetPaymentsAsync();
        Payments.Clear();
        foreach (var payment in payments)
            Payments.Add(payment);
        BillResult = $"Se cargaron {Payments.Count} pagos.";
    }

    private async Task LoadStaffAsync()
    {
        var users = await _users.GetAllStaffAsync();
        Staff.Clear();
        foreach (var user in users)
            Staff.Add(user);
        StaffStatus = $"Se cargaron {Staff.Count} usuarios.";
    }

    private async Task CreateStaffAsync()
    {
        var userTypeId = ParseRequiredGuid(StaffUserTypeId, "tipo de usuario");
        var contactId = ParseRequiredGuid(StaffContactId, "contacto");
        var user = new Users { Id = Guid.NewGuid(), UserName = StaffUsername.Trim(), Name = StaffName.Trim() };
        var hash = _passwordHasher.HashPassword(user, StaffPassword);

        await _users.AddUserAsync(new CreateUserCommand(
            user.Id, userTypeId, contactId, StaffName.Trim(), null, StaffUsername.Trim(), hash, true, TimeSpan.Zero));

        StaffName = StaffUsername = StaffPassword = StaffUserTypeId = StaffContactId = string.Empty;
        await LoadStaffAsync();
    }

    private async Task LoadMenuAsync()
    {
        var menu = await _menus.GetMenusAsync() ?? throw new InvalidOperationException("No hay menus disponibles.");
        MenuId = menu.Id.ToString();
        MenuName = menu.Name;
        MenuDescription = menu.Description;
        MenuPrice = menu.Price.ToString(CultureInfo.CurrentCulture);
        MenuTypeId = menu.MenuTypeId?.ToString() ?? string.Empty;
        MenuImage = menu.Img ?? string.Empty;
        MenuAvailable = menu.IsAvaliable;
        MenuStatus = "Menu cargado.";
    }

    private Task SaveMenuAsync()
    {
        var id = ParseRequiredGuid(MenuId, "menu");
        var typeId = ParseOptionalGuid(MenuTypeId, "tipo de menu");
        var price = ParseDecimal(MenuPrice, "precio");
        _menus.Update(new MenuDto(id, typeId, Required(MenuName, "nombre"), NullIfWhiteSpace(MenuImage),
            Required(MenuDescription, "descripcion"), price, MenuAvailable));
        MenuStatus = "Cambios guardados.";
        return Task.CompletedTask;
    }

    private async Task LoadInventoryAsync()
    {
        var item = await _inventory.GetInventaryAsync() ?? throw new InvalidOperationException("No hay productos activos.");
        DisplayInventory(item);
    }

    private async Task FindInventoryAsync()
    {
        var item = await _inventory.GetInventaryByNameAsync(Required(InventorySearchName, "nombre"))
            ?? throw new InvalidOperationException("No se encontro el producto.");
        DisplayInventory(item);
    }

    private void DisplayInventory(InventaryDto item)
    {
        InventoryId = item.Id.ToString();
        InventoryName = item.Name;
        InventoryDescription = item.Description;
        InventoryUnit = item.UnitMeasure;
        InventoryStock = item.Stock.ToString(CultureInfo.CurrentCulture);
        InventoryMinStock = item.MminStock.ToString(CultureInfo.CurrentCulture);
        InventoryActive = item.IsActivate;
        InventoryStatus = "Producto cargado.";
    }

    private async Task SaveInventoryAsync()
    {
        var item = new InventaryDto(ParseRequiredGuid(InventoryId, "producto"), Required(InventoryName, "nombre"),
            InventoryDescription, InventoryUnit, ParseDecimal(InventoryStock, "existencias"),
            ParseDecimal(InventoryMinStock, "existencias minimas"), InventoryActive, TimeSpan.Zero);
        var result = await _inventory.UpdateInventaryAsync(item)
            ?? throw new InvalidOperationException("No se encontro el producto para actualizar.");
        DisplayInventory(result);
        InventoryStatus = "Cambios guardados.";
    }

    private async Task FindOrderAsync()
    {
        var order = await _orders.GetOrderStatusAsync(Required(OrderStatusSearch, "estado"))
            ?? throw new InvalidOperationException("No se encontro un pedido con ese estado.");
        DisplayOrder(order);
    }

    private async Task LoadOrderDetailsAsync()
    {
        var details = await _orders.GetOrderDetailsAsync(Required(OrderId, "ID del pedido"))
            ?? throw new InvalidOperationException("El pedido no tiene detalles.");
        OrderDetailsResult = $"Cantidad: {details.Quantity} | Precio: {details.UnitPrice:C} | Cocina: {details.KitchenStatus} | {details.Notes}";
    }

    private async Task CreateOrderAsync()
    {
        var orderId = Guid.NewGuid();
        var quantity = ParseInt(OrderQuantity, "cantidad");
        var unitPrice = ParseInt(OrderUnitPrice, "precio unitario");
        var elapsed = ParseTimeSpan(OrderElapsed, "duracion");
        var order = new OrderDto(orderId, ParseOptionalGuid(OrderTableId, "mesa"), ParseOptionalGuid(OrderWaiterId, "mesero"),
            Required(OrderStatus, "estado"), elapsed);
        var detail = new OrderDetailsDto(Guid.NewGuid(), orderId, ParseOptionalGuid(OrderMenuId, "menu"), quantity,
            unitPrice, OrderNotes, Required(OrderKitchenStatus, "estado de cocina"));
        _orders.Add(order, detail);
        OrderId = orderId.ToString();
        OrderStatusResult = "Pedido creado.";
        await Task.CompletedTask;
    }

    private Task UpdateOrderAsync()
    {
        var order = new OrderDto(ParseRequiredGuid(OrderId, "pedido"), ParseOptionalGuid(OrderTableId, "mesa"),
            ParseOptionalGuid(OrderWaiterId, "mesero"), Required(OrderStatus, "estado"), ParseTimeSpan(OrderElapsed, "duracion"));
        _orders.Update(order);
        OrderStatusResult = "Pedido actualizado.";
        return Task.CompletedTask;
    }

    private Task DeleteOrderAsync()
    {
        _orders.Delete(new OrderDto(ParseRequiredGuid(OrderId, "pedido"), null, null, string.Empty, TimeSpan.Zero));
        OrderId = string.Empty;
        OrderStatusResult = "Pedido eliminado.";
        return Task.CompletedTask;
    }

    private void DisplayOrder(OrderDto order)
    {
        OrderId = order.Id.ToString();
        OrderTableId = order.TableID?.ToString() ?? string.Empty;
        OrderWaiterId = order.WaiterID?.ToString() ?? string.Empty;
        OrderStatus = order.Status;
        OrderElapsed = order.TimeSpan.ToString("c", CultureInfo.InvariantCulture);
        OrderStatusResult = "Pedido cargado.";
    }

    private async Task LoadTableAsync()
    {
        var table = await _tables.GetTablesAsync() ?? throw new InvalidOperationException("No hay mesas registradas.");
        DisplayTable(table);
    }

    private Task CreateTableAsync()
    {
        var table = new TableDto(Guid.NewGuid(), ParseInt(TableNumber, "numero de mesa"), ParseInt(TableCapacity, "capacidad"),
            Required(TableStatus, "estado"));
        _tables.Add(table);
        DisplayTable(table);
        TableResult = "Mesa creada.";
        return Task.CompletedTask;
    }

    private Task DeleteTableAsync()
    {
        _tables.Delete(ParseRequiredGuid(TableId, "mesa"));
        TableId = string.Empty;
        TableResult = "Mesa eliminada.";
        return Task.CompletedTask;
    }

    private void DisplayTable(TableDto table)
    {
        TableId = table.Id.ToString();
        TableNumber = table.Number.ToString(CultureInfo.CurrentCulture);
        TableCapacity = table.Capacity.ToString(CultureInfo.CurrentCulture);
        TableStatus = table.Status;
    }

    private async Task FindBillAsync()
    {
        var bill = await _bills.GetBillByAsync(ParseRequiredGuid(BillSearchId, "factura"))
            ?? throw new InvalidOperationException("No se encontro la factura.");
        BillResult = $"Factura {bill.Id}\nTotal: {bill.Total:C}\nMetodo: {bill.PaymentMethod}\nFecha/hora: {bill.PaidAt}";
    }

    private Task CreateBillAsync()
    {
        var quantity = ParseInt(BillQuantity, "cantidad");
        var unitPrice = ParseDecimal(BillUnitPrice, "precio unitario");
        var subtotal = quantity * unitPrice;
        var billId = Guid.NewGuid();
        var bill = new BillDto(billId, ParseOptionalGuid(BillOrderId, "pedido"), ParseOptionalGuid(BillCashierId, "cajero"),
            subtotal, ParseDecimal(BillTax, "impuesto"), ParseDecimal(BillTip, "propina"),
            subtotal + ParseDecimal(BillTax, "impuesto") + ParseDecimal(BillTip, "propina"),
            Required(BillPaymentMethod, "metodo de pago"), TimeSpan.Zero);
        var detail = new BillDetailsDto(Guid.NewGuid(), billId, ParseOptionalGuid(BillMenuId, "menu"), quantity, unitPrice, subtotal);
        _bills.GenerateBill(bill, detail);
        BillSearchId = billId.ToString();
        BillCreateResult = $"Factura creada: {billId}\nSubtotal: {subtotal:C} | Total: {bill.Total:C}";
        return Task.CompletedTask;
    }

    private async Task RunAsync(Func<Task> action, Action<string> setStatus)
    {
        try
        {
            await action();
        }
        catch (Exception exception)
        {
            setStatus($"Error: {exception.Message}");
        }
    }

    private static string Required(string? value, string field) =>
        string.IsNullOrWhiteSpace(value) ? throw new ArgumentException($"El campo {field} es obligatorio.") : value.Trim();

    private static string? NullIfWhiteSpace(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static Guid ParseRequiredGuid(string? value, string field) =>
        Guid.TryParse(value, out var result) && result != Guid.Empty
            ? result
            : throw new ArgumentException($"Ingresa un UUID valido para {field}.");

    private static Guid? ParseOptionalGuid(string? value, string field) =>
        string.IsNullOrWhiteSpace(value) ? null : ParseRequiredGuid(value, field);

    private static decimal ParseDecimal(string? value, string field) =>
        decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out var result)
            ? result
            : throw new ArgumentException($"Ingresa un numero valido para {field}.");

    private static int ParseInt(string? value, string field) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.CurrentCulture, out var result) && result > 0
            ? result
            : throw new ArgumentException($"Ingresa un entero mayor que cero para {field}.");

    private static TimeSpan ParseTimeSpan(string? value, string field) =>
        TimeSpan.TryParse(value, CultureInfo.InvariantCulture, out var result)
            ? result
            : throw new ArgumentException($"Ingresa una duracion valida (hh:mm:ss) para {field}.");

    private void SetProperty<T>(ref T backingField, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(backingField, value))
            return;

        backingField = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
