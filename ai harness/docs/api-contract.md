# API 契约

接口变更先在此更新，再写代码。统一返回 `ApiResult<T>`。

## 模板

### `<Controller>/<Action>`

- 方法：GET | POST
- 参数：
- 返回：`ApiResult<T>`
- 说明：

## Customer

### `Customer/GetCustomer`

- 方法：GET
- 参数：`pageIndex`, `pageSize`, `ownerId`, `customerIdentity?`, `email?`, `customerName?`
- 返回：`ApiResult<PageObject<CustomerEntity>>`

### `Customer/InsertCustomer` (POST) / `UpdateCustomer` (POST) / `DeleteCustomer` (POST)

- 详见 `api/Tickpay.API/Controllers/CustomerController.cs`
