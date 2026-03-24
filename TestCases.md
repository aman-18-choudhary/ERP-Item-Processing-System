# Item Processing System — Test Cases

## Module 1: Authentication

| ID | Description | Input | Expected Output |
|----|------------|-------|-----------------|
| **TC-AUTH-01** | Login with valid credentials | Email: `admin@test.com`, Password: `admin123` | Redirect to `/Item/Index`, Session stores user info |
| **TC-AUTH-02** | Login with wrong password | Email: `admin@test.com`, Password: `wrong` | Stay on login page, error: "Invalid email or password" |
| **TC-AUTH-03** | Login with non-existent email | Email: `nobody@test.com`, Password: `any` | Stay on login page, error: "Invalid email or password" |
| **TC-AUTH-04** | Login with empty email | Email: *(empty)*, Password: `admin123` | Validation error: "Email is required" |
| **TC-AUTH-05** | Login with empty password | Email: `admin@test.com`, Password: *(empty)* | Validation error: "Password is required" |
| **TC-AUTH-06** | Login with invalid email format | Email: `notanemail`, Password: `admin123` | Validation error: "Please enter a valid email" |
| **TC-AUTH-07** | Access protected page without login | Navigate to `/Item/Index` directly | Redirect to `/Account/Login` |
| **TC-AUTH-08** | Logout | Click Logout while logged in | Session cleared, redirect to Login page |
| **TC-AUTH-09** | Register with new email | Email: `new@test.com`, Password: `test123` | Success message, redirect to Login |
| **TC-AUTH-10** | Register with existing email | Email: `admin@test.com`, Password: `test123` | Error: "This email is already registered" |

---

## Module 2: Item CRUD Operations

### 2.1 Create Item

| ID | Description | Input | Expected Output |
|----|------------|-------|-----------------|
| **TC-CRT-01** | Create item with valid data | Name: `Steel Bar`, Weight: `100` | Item saved, redirect to Index, success message |
| **TC-CRT-02** | Create with empty name | Name: *(empty)*, Weight: `100` | Validation error: "Item name is required" |
| **TC-CRT-03** | Create with zero weight | Name: `Test`, Weight: `0` | Validation error: "Weight must be between 0.01 and 99999.99" |
| **TC-CRT-04** | Create with negative weight | Name: `Test`, Weight: `-5` | Validation error: "Weight must be between 0.01 and 99999.99" |
| **TC-CRT-05** | Create with very long name | Name: *(201 characters)*, Weight: `50` | Validation error: "Name cannot exceed 200 characters" |
| **TC-CRT-06** | Create with decimal weight | Name: `Copper Wire`, Weight: `45.75` | Item saved with weight `45.75` |

### 2.2 Edit Item

| ID | Description | Input | Expected Output |
|----|------------|-------|-----------------|
| **TC-EDT-01** | Edit item with valid data | Change Name to `Updated Bar`, Weight to `120` | Item updated, redirect to Index |
| **TC-EDT-02** | Edit with empty name | Name: *(empty)* | Validation error |
| **TC-EDT-03** | Edit a processed item | Edit item where `IsProcessed = true` | Error: "Cannot edit a processed item" |
| **TC-EDT-04** | Edit non-existent item | Navigate to `/Item/Edit/999` | 404 Not Found |

### 2.3 Delete Item

| ID | Description | Input | Expected Output |
|----|------------|-------|-----------------|
| **TC-DEL-01** | Delete item with no children | Confirm delete on leaf item | Item removed, redirect to Index |
| **TC-DEL-02** | Delete item with children | Confirm delete on parent item | Error: "Cannot delete: item has child items" |
| **TC-DEL-03** | Delete non-existent item | Navigate to `/Item/Delete/999` | 404 Not Found |

### 2.4 Search

| ID | Description | Input | Expected Output |
|----|------------|-------|-----------------|
| **TC-SRC-01** | Search with matching term | Search: `Steel` | Items containing "Steel" shown |
| **TC-SRC-02** | Search with no matches | Search: `xyznonexistent` | Empty list, "No items found" |
| **TC-SRC-03** | Search with empty string | Search: *(empty)* | All items shown (no filter) |
| **TC-SRC-04** | Clear search | Click "Clear" button | All items shown, search box cleared |

---

## Module 3: Process Item (Core Feature)

### 3.1 Happy Path

| ID | Description | Input | Expected Output |
|----|------------|-------|-----------------|
| **TC-PRC-01** | Process with valid children | Parent: `Steel Bar (100kg)`, Children: `Bolt (30kg)`, `Plate (40kg)` | Children created, parent marked processed, total 70 ≤ 100 ✅ |
| **TC-PRC-02** | Process using exact remaining weight | Parent: `100kg`, Children totaling `100kg` | Accepted — exact match is valid |
| **TC-PRC-03** | Process with single child | Parent: `50kg`, Child: `Scrap (30kg)` | Child created, parent processed |

### 3.2 Weight Validation

| ID | Description | Input | Expected Output |
|----|------------|-------|-----------------|
| **TC-WGT-01** | Total child weight exceeds parent | Parent: `100kg`, Children: `60kg + 50kg = 110kg` | Error: "Total weight exceeds parent weight. Remaining: 100 kg" |
| **TC-WGT-02** | Child weight is zero | Child Name: `Part`, Weight: `0` | Validation error: "Weight must be greater than 0" |
| **TC-WGT-03** | Child weight is negative | Child Weight: `-10` | Validation error on weight field |
| **TC-WGT-04** | Existing children + new children exceed | Parent `100kg` with existing child `60kg`, add new `50kg` | Error: "Total 110 kg exceeds parent 100 kg. Remaining: 40 kg" |

### 3.3 Edge Cases

| ID | Description | Input | Expected Output |
|----|------------|-------|-----------------|
| **TC-EDG-01** | Process already processed item | Click Process on processed item | Redirect with error: "Already processed" |
| **TC-EDG-02** | Submit with no children added | Remove all child rows and submit | Error: "At least one child item is required" |
| **TC-EDG-03** | Submit with all empty rows | Add rows but leave blank | Empty rows stripped, error if none remain |
| **TC-EDG-04** | Process non-existent parent | POST with `ParentId = 999` | Error: "Parent item not found" |
| **TC-EDG-05** | Duplicate child names | Two children named `Bolt` | Error: "Duplicate child names: Bolt" |
| **TC-EDG-06** | Remove middle row (index gap test) | Add 3 rows, delete row 2, submit | JS re-indexes to [0],[1] — both children saved correctly |
| **TC-EDG-07** | Very small decimal weight | Child weight: `0.01` | Accepted — minimum valid weight |

### 3.4 UI Behavior

| ID | Description | Action | Expected Result |
|----|------------|--------|-----------------|
| **TC-UI-01** | Real-time weight display | Type child weights | Remaining weight updates instantly |
| **TC-UI-02** | Over-weight color indicator | Total exceeds parent | Remaining weight turns RED |
| **TC-UI-03** | Near-limit warning | Total within 80% of parent | Remaining weight turns YELLOW |
| **TC-UI-04** | Submit button disabled | Weight exceeded | Submit button becomes unclickable |
| **TC-UI-05** | Add row button | Click "Add Row" | New input row appears with correct index |
| **TC-UI-06** | Remove last row prevention | Try removing only remaining row | Alert: "At least one child is required" |

---

## Module 4: Tree View

| ID | Description | Input | Expected Output |
|----|------------|-------|-----------------|
| **TC-TRE-01** | Display root items | Multiple root items exist | All roots shown at top level |
| **TC-TRE-02** | Display nested hierarchy | Parent → Child → Grandchild exist | Three-level tree rendered correctly |
| **TC-TRE-03** | Empty tree | No items in database | "No items in the tree" message |
| **TC-TRE-04** | Processed badge in tree | Processed item in tree | Green "Processed" badge shown |
| **TC-TRE-05** | View link in tree nodes | Click "View" on a tree node | Navigates to item Details page |
