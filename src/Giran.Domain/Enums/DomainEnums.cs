namespace Giran.Domain.Enums;

public enum DueStatus
{
    Pending = 0,
    PartiallyPaid = 1,
    Paid = 2,
    Overdue = 3,
    Waived = 4
}

public enum PaymentMethod
{
    Cash = 0,
    BankTransfer = 1,
    VodafoneCash = 2,
    InstaPay = 3,
    Cheque = 4,
    Other = 5
}

public enum ExpenseCategory
{
    Cleaning = 0,
    Security = 1,
    Utilities = 2,
    Elevator = 3,
    Repairs = 4,
    Landscaping = 5,
    Salaries = 6,
    Other = 7
}

public enum MaintenanceCategory
{
    Plumbing = 0,
    Electrical = 1,
    Elevator = 2,
    Cleaning = 3,
    Security = 4,
    Structural = 5,
    Other = 6
}

public enum MaintenancePriority
{
    Low = 0,
    Normal = 1,
    High = 2,
    Urgent = 3
}

public enum MaintenanceStatus
{
    Open = 0,
    InProgress = 1,
    Resolved = 2,
    Rejected = 3
}
