# API Testing Guide

Complete guide for testing the User Management API using Swagger UI, Scalar UI, and other tools.

---

## 🧪 Testing with Swagger UI and Scalar UI

### Step 1: Start the Application

```bash
dotnet run
```

### Step 2: Open API Documentation UI

Navigate to either: **https://localhost:7204/swagger** (Swagger UI) or **https://localhost:7204/scalar/v1** (Scalar UI)

(Port may vary - check console output)

**Note:** Both Swagger UI and Scalar UI are enabled in Development.

---

## 📋 Test Scenarios

### ✅ Scenario 1: GET All Users (200 OK)

**Endpoint**: `GET /api/users`

**Steps**:
1. Expand the `GET /api/users` endpoint
2. Click "Try it out"
3. Click "Execute"

**Expected Response**: 200 OK
```json
[
  {
    "id": 1,
    "name": "John Doe",
    "email": "john.doe@example.com",
    "age": 30
  },
  {
    "id": 2,
    "name": "Jane Smith",
    "email": "jane.smith@example.com",
    "age": 25
  },
  {
    "id": 3,
    "name": "Bob Johnson",
    "email": "bob.johnson@example.com",
    "age": 35
  }
]
```

---

### ✅ Scenario 2: GET User by ID (200 OK)

**Endpoint**: `GET /api/users/{id}`

**Steps**:
1. Expand the `GET /api/users/{id}` endpoint
2. Click "Try it out"
3. Enter `1` in the `id` field
4. Click "Execute"

**Expected Response**: 200 OK
```json
{
  "id": 1,
  "name": "John Doe",
  "email": "john.doe@example.com",
  "age": 30
}
```

---

### ❌ Scenario 3: GET User by ID (404 Not Found)

**Endpoint**: `GET /api/users/{id}`

**Steps**:
1. Expand the `GET /api/users/{id}` endpoint
2. Click "Try it out"
3. Enter `999` in the `id` field
4. Click "Execute"

**Expected Response**: 404 Not Found
```json
{
  "message": "User with ID 999 not found"
}
```

---

### ✅ Scenario 4: POST Create User (201 Created)

**Endpoint**: `POST /api/users`

**Steps**:
1. Expand the `POST /api/users` endpoint
2. Click "Try it out"
3. Replace the request body with:

```json
{
  "name": "Alice Williams",
  "email": "alice.williams@example.com",
  "age": 28
}
```

4. Click "Execute"

**Expected Response**: 201 Created
```json
{
  "id": 4,
  "name": "Alice Williams",
  "email": "alice.williams@example.com",
  "age": 28
}
```

**Note**: The response includes a `Location` header pointing to the new resource.

---

### ❌ Scenario 5: POST Create User - Invalid Email (400 Bad Request)

**Endpoint**: `POST /api/users`

**Steps**:
1. Expand the `POST /api/users` endpoint
2. Click "Try it out"
3. Enter invalid data:

```json
{
  "name": "Invalid User",
  "email": "not-an-email",
  "age": 25
}
```

4. Click "Execute"

**Expected Response**: 400 Bad Request
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Email": [
      "Invalid email format"
    ]
  }
}
```

---

### ❌ Scenario 6: POST Create User - Missing Required Fields (400 Bad Request)

**Endpoint**: `POST /api/users`

**Steps**:
1. Expand the `POST /api/users` endpoint
2. Click "Try it out"
3. Enter incomplete data:

```json
{
  "name": "Test"
}
```

4. Click "Execute"

**Expected Response**: 400 Bad Request
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Email": [
      "Email is required"
    ],
    "Age": [
      "Age is required"
    ]
  }
}
```

---

### ❌ Scenario 7: POST Create User - Age Out of Range (400 Bad Request)

**Endpoint**: `POST /api/users`

**Steps**:
1. Expand the `POST /api/users` endpoint
2. Click "Try it out"
3. Enter invalid age:

```json
{
  "name": "Too Old User",
  "email": "old@example.com",
  "age": 200
}
```

4. Click "Execute"

**Expected Response**: 400 Bad Request
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Age": [
      "Age must be between 1 and 150"
    ]
  }
}
```

---

### ✅ Scenario 8: PUT Update User (200 OK)

**Endpoint**: `PUT /api/users/{id}`

**Steps**:
1. Expand the `PUT /api/users/{id}` endpoint
2. Click "Try it out"
3. Enter `1` in the `id` field
4. Update the request body:

```json
{
  "id": 1,
  "name": "John Updated",
  "email": "john.updated@example.com",
  "age": 31
}
```

5. Click "Execute"

**Expected Response**: 200 OK
```json
{
  "id": 1,
  "name": "John Updated",
  "email": "john.updated@example.com",
  "age": 31
}
```

---

### ❌ Scenario 9: PUT Update User - Not Found (404 Not Found)

**Endpoint**: `PUT /api/users/{id}`

**Steps**:
1. Expand the `PUT /api/users/{id}` endpoint
2. Click "Try it out"
3. Enter `999` in the `id` field
4. Update the request body:

```json
{
  "id": 999,
  "name": "Non Existent",
  "email": "nonexistent@example.com",
  "age": 25
}
```

5. Click "Execute"

**Expected Response**: 404 Not Found
```json
{
  "message": "User with ID 999 not found"
}
```

---

### ❌ Scenario 10: PUT Update User - Invalid Data (400 Bad Request)

**Endpoint**: `PUT /api/users/{id}`

**Steps**:
1. Expand the `PUT /api/users/{id}` endpoint
2. Click "Try it out"
3. Enter `1` in the `id` field
4. Update with invalid data:

```json
{
  "id": 1,
  "name": "U",
  "email": "invalid-email",
  "age": 0
}
```

5. Click "Execute"

**Expected Response**: 400 Bad Request
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Name": [
      "Name must be between 2 and 100 characters"
    ],
    "Email": [
      "Invalid email format"
    ],
    "Age": [
      "Age must be between 1 and 150"
    ]
  }
}
```

---

### ✅ Scenario 11: DELETE User (200 OK)

**Endpoint**: `DELETE /api/users/{id}`

**Steps**:
1. Expand the `DELETE /api/users/{id}` endpoint
2. Click "Try it out"
3. Enter `3` in the `id` field
4. Click "Execute"

**Expected Response**: 200 OK
```json
{
  "message": "User deleted successfully"
}
```

**Verify**: Try to GET user with ID 3 - should return 404

---

### ❌ Scenario 12: DELETE User - Not Found (404 Not Found)

**Endpoint**: `DELETE /api/users/{id}`

**Steps**:
1. Expand the `DELETE /api/users/{id}` endpoint
2. Click "Try it out"
3. Enter `999` in the `id` field
4. Click "Execute"

**Expected Response**: 404 Not Found
```json
{
  "message": "User with ID 999 not found"
}
```

---

## 🔍 Testing with Postman

### Import Collection

Create a new Postman collection and add these requests:

#### 1. Get All Users
- **Method**: GET
- **URL**: `https://localhost:7204/api/users`

#### 2. Get User By ID
- **Method**: GET
- **URL**: `https://localhost:7204/api/users/1`

#### 3. Create User
- **Method**: POST
- **URL**: `https://localhost:7204/api/users`
- **Headers**: `Content-Type: application/json`
- **Body** (raw JSON):
```json
{
  "name": "Postman Test User",
  "email": "postman@example.com",
  "age": 27
}
```

#### 4. Update User
- **Method**: PUT
- **URL**: `https://localhost:7204/api/users/1`
- **Headers**: `Content-Type: application/json`
- **Body** (raw JSON):
```json
{
  "id": 1,
  "name": "Updated from Postman",
  "email": "postman.updated@example.com",
  "age": 28
}
```

#### 5. Delete User
- **Method**: DELETE
- **URL**: `https://localhost:7204/api/users/1`

---

## 🖥️ Testing with cURL

### GET All Users
```bash
curl -X GET "https://localhost:7204/api/users" -k -H "accept: application/json"
```

### GET User by ID
```bash
curl -X GET "https://localhost:7204/api/users/1" -k -H "accept: application/json"
```

### POST Create User
```bash
curl -X POST "https://localhost:7204/api/users" \
  -k \
  -H "accept: application/json" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "cURL Test User",
    "email": "curl@example.com",
    "age": 26
  }'
```

### PUT Update User
```bash
curl -X PUT "https://localhost:7204/api/users/1" \
  -k \
  -H "accept: application/json" \
  -H "Content-Type: application/json" \
  -d '{
    "id": 1,
    "name": "Updated via cURL",
    "email": "curl.updated@example.com",
    "age": 29
  }'
```

### DELETE User
```bash
curl -X DELETE "https://localhost:7204/api/users/1" \
  -k \
  -H "accept: application/json"
```

---

## 📊 Validation Test Matrix

| Field | Valid Input | Invalid Input | Expected Result |
|-------|-------------|---------------|-----------------|
| Name | "John Doe" | "" | 400 - Required |
| Name | "AB" | "A" | 400 - Min 2 chars |
| Name | "Valid Name" | (101 chars) | 400 - Max 100 chars |
| Email | "test@example.com" | "invalid" | 400 - Invalid format |
| Email | "valid@test.com" | "" | 400 - Required |
| Age | 25 | 0 | 400 - Min 1 |
| Age | 150 | 151 | 400 - Max 150 |
| Age | 30 | -5 | 400 - Min 1 |

---

## 🔎 Middleware Logging Verification

### Check Console Output

When testing, verify these log entries appear:

#### Successful GET Request
```
[INFO] Incoming Request: GET /api/users from 127.0.0.1
[INFO] Fetching all users
[INFO] Completed Request: GET /api/users - Status: 200 - Duration: 15ms
```

#### Successful POST Request
```
[INFO] Incoming Request: POST /api/users from 127.0.0.1
[INFO] Creating new user: Alice Williams
[INFO] User created successfully with ID: 4
[INFO] Completed Request: POST /api/users - Status: 201 - Duration: 8ms
```

#### Failed Request (404)
```
[INFO] Incoming Request: GET /api/users/999 from 127.0.0.1
[WARN] User with ID 999 not found
[INFO] Completed Request: GET /api/users/999 - Status: 404 - Duration: 3ms
```

---

## ✅ Complete Test Sequence

Run these tests in order to verify all functionality:

1. ✅ GET all users - Verify 3 default users exist
2. ✅ GET user by ID 1 - Verify user details
3. ✅ POST create new user - Verify 201 Created
4. ✅ GET all users - Verify 4 users now exist
5. ✅ GET newly created user - Verify correct data
6. ✅ PUT update user ID 1 - Verify 200 OK
7. ✅ GET user ID 1 - Verify updated data
8. ✅ DELETE user ID 3 - Verify 200 OK
9. ✅ GET user ID 3 - Verify 404 Not Found
10. ✅ GET all users - Verify 3 users remain

### Validation Tests:
11. ❌ POST with invalid email - Verify 400 Bad Request
12. ❌ POST with missing fields - Verify 400 Bad Request
13. ❌ POST with age > 150 - Verify 400 Bad Request
14. ❌ PUT with invalid data - Verify 400 Bad Request
15. ❌ GET non-existent ID - Verify 404 Not Found
16. ❌ DELETE non-existent ID - Verify 404 Not Found

---

## 📸 Screenshot Checklist for Documentation

Capture these screenshots for your assignment:

1. ✅ Swagger UI homepage
2. ✅ GET all users - 200 response
3. ✅ POST create user - 201 response
4. ✅ POST invalid data - 400 validation errors
5. ✅ PUT update user - 200 response
6. ✅ DELETE user - 200 response
7. ✅ GET non-existent user - 404 response
8. ✅ Console logs showing middleware output

---

## 🎯 Assignment Grading Checklist

Before submission, verify:

- [ ] All GET endpoints return correct status codes
- [ ] All POST endpoints return correct status codes
- [ ] All PUT endpoints return correct status codes
- [ ] All DELETE endpoints return correct status codes
- [ ] Validation works for all required fields
- [ ] Email validation works correctly
- [ ] Age range validation works correctly
- [ ] 404 errors returned for non-existent users
- [ ] 400 errors returned for invalid data
- [ ] Middleware logs appear in console
- [ ] Swagger UI is accessible and functional
- [ ] All endpoints tested and working

---

**Happy Testing! 🧪**
