
using C_AdvancePROJECT;
using C_AdvancePROJECT.services;
using C_AdvancePROJECT.User;
InitializeServices();

Console.WriteLine("┌─────────────────────────────────────────────┐");
Console.WriteLine("│   نظام إدارة المستودعات - Warehouse Management System  │");
Console.WriteLine("└─────────────────────────────────────────────┘");

bool exit = false;

while (!exit)
{
    Console.Clear();
    DisplayMainMenu();

    var choice = ConsoleHelper.ReadInt("اختر الخيار: ");

    switch (choice)
    {
        case 1:
            Login();
            break;
        case 2:
            Register();
            break;
        case 3:
            exit = true;
            Console.WriteLine("شكراً لاستخدام النظام. مع السلامة!");
            break;
        default:
            Console.WriteLine("خيار غير صالح. حاول مرة أخرى.");
            ConsoleHelper.PressAnyKey();
            break;
    }
}
    }

    static void InitializeServices()
{
    _authService = new AuthenticationService();
    _categoryService = new CategoryService();
    _productService = new ProductService(_categoryService);
    _orderService = new OrderService(_productService);
    _posService = new POSService(_productService, _orderService);
    _reportService = new ReportService(_orderService);
    _userService = new UserService();
}

static void DisplayMainMenu()
{
    Console.WriteLine("╔══════════════════════════════════════════════╗");
    Console.WriteLine("║                القائمة الرئيسية             ║");
    Console.WriteLine("╠══════════════════════════════════════════════╣");
    Console.WriteLine("║ 1. تسجيل الدخول                              ║");
    Console.WriteLine("║ 2. تسجيل حساب جديد                          ║");
    Console.WriteLine("║ 3. خروج                                      ║");
    Console.WriteLine("╚══════════════════════════════════════════════╝");
}

static void Login()
{
    Console.Clear();
    Console.WriteLine("╔══════════════════════════════════════════════╗");
    Console.WriteLine("║                تسجيل الدخول                  ║");
    Console.WriteLine("╚══════════════════════════════════════════════╝");

    string username = ConsoleHelper.ReadString("اسم المستخدم: ");
    string password = ConsoleHelper.ReadPassword("كلمة المرور: ");

    try
    {
        var user = _authService.Authenticate(username, password);

        if (user != null)
        {
            Console.WriteLine($"مرحباً {user.Username}!");
            ConsoleHelper.PressAnyKey();

            if (user.Role == UserRole.Admin || user.Role == UserRole.Manager)
            {
                ShowAdminMenu(user);
            }
            else
            {
                ShowEmployeeMenu(user);
            }
        }
        else
        {
            Console.WriteLine("اسم المستخدم أو كلمة المرور غير صحيحة");
            ConsoleHelper.PressAnyKey();
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"حدث خطأ: {ex.Message}");
        ConsoleHelper.PressAnyKey();
    }
}

static void ShowAdminMenu(User user)
{
    bool logout = false;

    while (!logout)
    {
        Console.Clear();
        Console.WriteLine($"╔══════════════════════════════════════════════╗");
        Console.WriteLine($"║           لوحة التحكم - {user.Role,-10}         ║");
        Console.WriteLine($"╠══════════════════════════════════════════════╣");
        Console.WriteLine($"║ 1. إدارة المستخدمين                          ║");
        Console.WriteLine($"║ 2. إدارة التصنيفات                           ║");
        Console.WriteLine($"║ 3. إدارة المنتجات                           ║");
        Console.WriteLine($"║ 4. نقطة البيع (POS)                         ║");
        Console.WriteLine($"║ 5. إدارة الطلبات                             ║");
        Console.WriteLine($"║ 6. التقارير                                  ║");
        Console.WriteLine($"║ 7. تسجيل الخروج                             ║");
        Console.WriteLine($"╚══════════════════════════════════════════════╝");

        var choice = ConsoleHelper.ReadInt("اختر الخيار: ");

        switch (choice)
        {
            case 1:
                ManageUsers();
                break;
            case 2:
                ManageCategories();
                break;
            case 3:
                ManageProducts();
                break;
            case 4:
                ProcessPOS();
                break;
            case 5:
                ManageOrders();
                break;
            case 6:
                ShowReports();
                break;
            case 7:
                logout = true;
                break;
            default:
                Console.WriteLine("خيار غير صالح");
                break;
        }
    }
}

static void ManageUsers()
{
    Console.Clear();
    Console.WriteLine("إدارة المستخدمين - سيتم تنفيذها هنا");
    ConsoleHelper.PressAnyKey();
}

static void ProcessPOS()
{
    bool back = false;

    while (!back)
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════════╗");
        Console.WriteLine("║             نقطة البيع (POS)                 ║");
        Console.WriteLine("╠══════════════════════════════════════════════╣");
        Console.WriteLine("║ 1. بدء عملية بيع جديدة                       ║");
        Console.WriteLine("║ 2. إضافة منتج إلى السلة                      ║");
        Console.WriteLine("║ 3. عرض محتويات السلة                         ║");
        Console.WriteLine("║ 4. إتمام عملية الشراء                       ║");
        Console.WriteLine("║ 5. العودة للقائمة الرئيسية                  ║");
        Console.WriteLine("╚══════════════════════════════════════════════╝");

        var choice = ConsoleHelper.ReadInt("اختر الخيار: ");

        switch (choice)
        {
            case 1:
                _posService.StartNewSale();
                break;
            case 2:
                var productId = ConsoleHelper.ReadInt("رقم المنتج: ");
                var quantity = ConsoleHelper.ReadInt("الكمية: ");
                _posService.AddToCart(productId, quantity);
                break;
            case 3:
                _posService.ViewCart();
                break;
            case 4:
                var customerName = ConsoleHelper.ReadString("اسم العميل: ");
                var paymentMethod = PaymentMethod.Cash; // Simplified
                _posService.Checkout(customerName, 1, paymentMethod);
                break;
            case 5:
                back = true;
                break;
        }

        if (choice != 5)
        {
            ConsoleHelper.PressAnyKey();
        }
    }
}

static void ShowReports()
{
    bool back = false;

    while (!back)
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════════╗");
        Console.WriteLine("║                  التقارير                    ║");
        Console.WriteLine("╠══════════════════════════════════════════════╣");
        Console.WriteLine("║ 1. تقرير المبيعات الشهري                     ║");
        Console.WriteLine("║ 2. فواتير عميل معين                         ║");
        Console.WriteLine("║ 3. العودة للقائمة الرئيسية                  ║");
        Console.WriteLine("╚══════════════════════════════════════════════╝");

        var choice = ConsoleHelper.ReadInt("اختر الخيار: ");

        switch (choice)
        {
            case 1:
                var year = ConsoleHelper.ReadInt("السنة: ");
                var month = ConsoleHelper.ReadInt("الشهر: ");
                var report = _reportService.GenerateMonthlyReport(year, month);
                Console.WriteLine(report);
                break;
            case 2:
                var customerName = ConsoleHelper.ReadString("اسم العميل: ");
                var invoices = _reportService.GenerateCustomerInvoices(customerName);
                Console.WriteLine(invoices);
                break;
            case 3:
                back = true;
                break;
        }

        if (choice != 3)
        {
            ConsoleHelper.PressAnyKey();
        }
    }
}

static void Register()
{
    Console.Clear();
    Console.WriteLine("تسجيل حساب جديد - سيتم تنفيذها هنا");
    ConsoleHelper.PressAnyKey();
}

static void ShowEmployeeMenu(User user)
{
    Console.WriteLine("لوحة الموظف - سيتم تنفيذها هنا");
    ConsoleHelper.PressAnyKey();
}

static void ManageCategories()
{
    Console.WriteLine("إدارة التصنيفات - سيتم تنفيذها هنا");
    ConsoleHelper.PressAnyKey();
}

static void ManageProducts()
{
    Console.WriteLine("إدارة المنتجات - سيتم تنفيذها هنا");
    ConsoleHelper.PressAnyKey();
}

static void ManageOrders()
{
    Console.WriteLine("إدارة الطلبات - سيتم تنفيذها هنا");
    ConsoleHelper.PressAnyKey();
}
}
    }
         