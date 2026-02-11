# Negative Test Matrix

- Invalid PAN rejected by validator + application status set NeedMoreInfo.
- Fake income anomaly increases risk score and routes to UnderReview.
- Payment tampering blocked by Razorpay signature verification.
- Expired verification/reset token returns bad request.
- Double repayment blocked if statement already paid.
- Partial repayment below minimum leaves interest carry-forward.
- Credit limit exceeded blocks credit checkout.
- Payment webhook replay ignored using idempotency/event key.
- Concurrent stock purchase resolved by RowVersion checks.
- Unauthorized admin access returns 403 due to role policy.
