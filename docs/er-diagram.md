# ER Diagram (Textual)

- **Users** 1..* **Orders**
- **Orders** 1..* **OrderItems**
- **OrderItems** *..1 **Products**
- **Products** *..1 **Categories**
- **Orders** 1..* **Payments**
- **Users** 1..* **CreditCardApplications**
- **Users** 1..* **CreditCards**
- **CreditCards** 1..* **CreditTransactions**
- **CreditCards** 1..* **CreditStatements**
- **CreditStatements** 1..* **CreditRepayments**
- **Users** 1..* **FraudLogs**
- **Users** 1..* **AuditLogs**
- **Users** 1..* **EmailTokens**
- **Users** 1..* **PasswordResetTokens**

All transactional tables include:
- `RowVersion` for optimistic concurrency.
- `IsDeleted` for soft delete.
- `CreatedOnUtc` and `ModifiedOnUtc` audit stamps.
