# StudentPortalApi — API Documentation

## Base URLs

- **API base URL (local)**: `https://localhost:<port>`
- **Swagger UI**: `https://localhost:<port>/swagger`

## API versioning

This API uses **URL segment versioning**:

- **v1.0**: `https://localhost:<port>/api/v1.0/...`
- **v1.1**: `https://localhost:<port>/api/v1.1/...`

Both versions exist for the controllers in this project. The **full update** endpoint (`PUT`) for students is available in **v1.1 only**.

## Response wrapper (`ApiResponse<T>`)

Some endpoints return a common wrapper:

- **success**: boolean indicating success/failure
- **message**: human-friendly message
- **data**: the payload (when successful)
- **errors**: optional list/details (when validation fails)

Note: Some student endpoints return raw DTOs/lists (not wrapped) as implemented in the current controllers.

## Authentication

### Register

**POST** `/api/v1.0/auth/register` (also available under `/api/v1.1/auth/register`)

Request body (JSON):

```json
{
  "firstName": "Felix",
  "lastName": "Owusu",
  "email": "felix@example.com",
  "password": "Passw0rd!"
}
```

Example `curl`:

```bash
curl -k -X POST "https://localhost:<port>/api/v1.0/auth/register" \
  -H "Content-Type: application/json" \
  -d '{"firstName":"Felix","lastName":"Owusu","email":"felix@example.com","password":"Passw0rd!"}'
```

### Login

**POST** `/api/v1.0/auth/login` (also available under `/api/v1.1/auth/login`)

Request body (JSON):

```json
{
  "email": "felix@example.com",
  "password": "Passw0rd!"
}
```

Example `curl`:

```bash
curl -k -X POST "https://localhost:<port>/api/v1.0/auth/login" \
  -H "Content-Type: application/json" \
  -d '{"email":"felix@example.com","password":"Passw0rd!"}'
```

### Using the access token

On successful register/login, the response contains:

- **accessToken**: JWT used for authenticated calls

Send it on requests as:

- `Authorization: Bearer <accessToken>`

## Student endpoints (requires auth)

Base route:

- `/api/v1.0/students`
- `/api/v1.1/students`

### Get all students

**GET** `/api/v1.0/students`

Example `curl`:

```bash
curl -k "https://localhost:<port>/api/v1.0/students" \
  -H "Authorization: Bearer <token>"
```

### Get student by id

**GET** `/api/v1.0/students/{id}`

Example `curl`:

```bash
curl -k "https://localhost:<port>/api/v1.0/students/1" \
  -H "Authorization: Bearer <token>"
```

### Create student (multipart/form-data)

**POST** `/api/v1.0/students`

Consumes: `multipart/form-data` or `application/x-www-form-urlencoded`

Required fields (see DTOs): `firstName`, `lastName`, `phone`, `genderId`, `collegeId`, `programmeId`, `departmentId`, `facultyId`, `levelId`, `userId`.

Example `curl` (no photo):

```bash
curl -k -X POST "https://localhost:<port>/api/v1.0/students" \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  --data-urlencode "firstName=Felix" \
  --data-urlencode "lastName=Owusu" \
  --data-urlencode "phone=0200000000" \
  --data-urlencode "genderId=1" \
  --data-urlencode "collegeId=1" \
  --data-urlencode "programmeId=1" \
  --data-urlencode "departmentId=1" \
  --data-urlencode "facultyId=1" \
  --data-urlencode "levelId=1" \
  --data-urlencode "userId=<user-id>"
```

### Patch student (multipart/form-data)

**PATCH** `/api/v1.0/students/{id}`

Only provided fields are changed.

Example `curl`:

```bash
curl -k -X PATCH "https://localhost:<port>/api/v1.0/students/1" \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  --data-urlencode "phone=0244444444"
```

### Full update (replace) — v1.1 only

**PUT** `/api/v1.1/students/{id}`

This endpoint is present in the current code under API version **1.1** only.

Example `curl`:

```bash
curl -k -X PUT "https://localhost:<port>/api/v1.1/students/1" \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  --data-urlencode "firstName=Felix" \
  --data-urlencode "lastName=Owusu" \
  --data-urlencode "phone=0200000000" \
  --data-urlencode "genderId=1" \
  --data-urlencode "collegeId=1" \
  --data-urlencode "programmeId=1" \
  --data-urlencode "departmentId=1" \
  --data-urlencode "facultyId=1" \
  --data-urlencode "levelId=1" \
  --data-urlencode "userId=<user-id>"
```

### Delete student

**DELETE** `/api/v1.0/students/{id}`

Example `curl`:

```bash
curl -k -X DELETE "https://localhost:<port>/api/v1.0/students/1" \
  -H "Authorization: Bearer <token>"
```

## Common status codes

- **200 OK**: successful request (GET, login, patch/update)
- **201 Created**: successful create
- **204 No Content**: successful delete
- **400 Bad Request**: validation/invalid input
- **401 Unauthorized**: missing/invalid token or invalid credentials
- **404 Not Found**: resource not found (e.g., student id does not exist)

