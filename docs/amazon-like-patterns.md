# Amazon-like System Patterns Applied

- **Micro-boundary thinking with modular monolith start:** clear bounded contexts for Catalog, Checkout, Payments, Credit.
- **Idempotency everywhere:** payment and repayment APIs use idempotency keys to avoid double charges.
- **Saga/event style workflows:** order state and payment confirmation modeled with explicit transitions.
- **Defense-in-depth security:** tokenized flows, encrypted PCI data, role isolation, audit trails.
- **Operational excellence:** correlation IDs + structured logs + background billing automation + fraud rules.
