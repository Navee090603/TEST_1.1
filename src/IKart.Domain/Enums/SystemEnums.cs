namespace IKart.Domain.Enums;

public enum OrderStatus { Pending, Paid, Packed, Shipped, Delivered, Returned }
public enum CardType { Silver, Gold, Platinum }
public enum CreditApplicationStatus { Pending, UnderReview, Approved, Rejected, NeedMoreInfo }
public enum CreditCardStatus { Active, Frozen, Blocked, Closed }
public enum PaymentStatus { Initiated, Success, Failed, Timeout, Refunded }
