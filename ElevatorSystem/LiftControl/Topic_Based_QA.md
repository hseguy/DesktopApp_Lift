# Lift Control System - Topic-Based Q&A Guide

## 1. OOPS (Object-Oriented Programming)

### Q1: Explain the four pillars of OOP in your code.
**Answer:**
"In my project, I've implemented all four OOP principles:

**1. Encapsulation**: 
- Private field `_connectionString` in `DBContext.cs` hides database connection details
- Private fields in `Form1.cs` like `lift`, `dBContext`, `dt` protect internal state
- Public methods provide controlled access to data

**2. Abstraction**:
- `ILiftState` interface abstracts lift operations without exposing implementation
- `Lift` class methods like `MovingUp()` hide state management complexity
- `DBContext` class abstracts database operations

**3. Inheritance**:
- `Form1 : Form` - inherits Windows Forms functionality
- State classes implement `ILiftState` interface (contract inheritance)

**4. Polymorphism**:
- Runtime polymorphism: `_CurrentState.MovingUp(this)` produces different behavior based on which state object is stored
- All state classes implement same interface but with different implementations"

### Q2: Show an example of Encapsulation in your code.
**Answer:**
```csharp
// In DBContext.cs
public class DBContext
{
    // ENCAPSULATION: Private field - connection string is hidden
    private string _connectionString = @"Server=DREAMER; Database=liftDemo; ...";
    
    // ENCAPSULATION: Public method provides controlled access
    public void InsertLogsIntoDB(DataTable dt)
    {
        // Internal implementation is hidden
        // Users don't need to know how database connection works
    }
}
```
"The `_connectionString` is private, so other classes cannot access it directly. Only public methods like `InsertLogsIntoDB()` can use it, ensuring data protection and controlled access."

### Q3: How do you use Polymorphism?
**Answer:**
```csharp
// In Lift.cs
public ILiftState _CurrentState;  // Can hold any state object

public void MovingUp()
{
    // POLYMORPHISM: Same call, different behavior
    _CurrentState.MovingUp(this);
    // If _CurrentState = DoorClosedState → changes to MovingUpState
    // If _CurrentState = MovingUpState → moves lift up
    // If _CurrentState = DoorOpenState → closes doors first
}
```
"Polymorphism allows the same method call to produce different behaviors based on which state object is stored in `_CurrentState`. This eliminates the need for complex if-else statements."

---

## 2. DESIGN PATTERNS (Components)

### Q4: What design pattern did you use and what are its components?
**Answer:**
"I implemented the **State Design Pattern** which has four main components:

**1. Interface (Abstraction)**: `ILiftState.cs`
```csharp
internal interface ILiftState
{
    void MovingUp(Lift lift);
    void MovingDown(Lift lift);
    void OpenDoor(Lift lift);
    void CloseDoor(Lift lift);
}
```

**2. Concrete States (Implementation)**: 7 state classes in `concreteClass/` folder
- `DoorClosedState.cs`
- `DoorOpeningState.cs`
- `DoorOpenState.cs`
- `DoorClosingState.cs`
- `MovingUpState.cs`
- `MovingDownState.cs`
- `IdleState.cs`

**3. Context (State Storage)**: `Lift.cs`
```csharp
public ILiftState _CurrentState;  // Stores current state
public void SetState(ILiftState state) { _CurrentState = state; }
```

**4. Client (UI)**: `Form1.cs`
- Button click handlers trigger state changes
- `btnUp_Click()` → calls `lift.MovingUp()`
- `btnOpen_Click()` → calls `lift.OpenDoor()`"

### Q5: Explain each component of State Design Pattern in your code.
**Answer:**
"**Component 1 - Interface (ILiftState)**:
- Defines the contract that all states must follow
- Located in `stateInterface/ILiftState.cs`
- Contains 4 abstract methods: MovingUp, MovingDown, OpenDoor, CloseDoor

**Component 2 - Concrete States**:
- Each state class implements `ILiftState`
- Each has different behavior for the same methods
- Example: `DoorClosedState.MovingUp()` transitions to MovingUpState, while `MovingUpState.MovingUp()` actually moves the lift

**Component 3 - Context (Lift class)**:
- Stores the current state in `_CurrentState` field
- Provides `SetState()` method to change state
- Delegates operations to current state: `_CurrentState.MovingUp(this)`

**Component 4 - Client (Form1)**:
- User interface that triggers state changes
- Doesn't know about concrete states, only calls `lift.MovingUp()`, etc.
- Client code is simple and doesn't need complex conditionals"

### Q6: Why is State Design Pattern better than using if-else statements?
**Answer:**
"Without State Pattern, I would need code like:
```csharp
if (isDoorClosed && !isMoving)
{
    // start moving
}
else if (isMoving && direction == "up")
{
    // move up
}
else if (isDoorOpen && !isMoving)
{
    // close doors first
}
// ... many more conditions
```

With State Pattern:
- Each state handles its own behavior
- No complex conditionals
- Easy to add new states without modifying existing code
- Code is more maintainable and follows Single Responsibility Principle"

---

## 3. DBMS - CONNECTION

### Q7: How do you establish database connection in your project?
**Answer:**
```csharp
// In DBContext.cs
public class DBContext
{
    // Connection string stored as private field
    private string _connectionString = @"Server=DREAMER; Database=liftDemo; 
                                        Trusted_Connection=True; 
                                        TrustServerCertificate=True;";
    
    // Connection established in each method using 'using' statement
    public void InsertLogsIntoDB(DataTable dt)
    {
        using(SqlConnection conn = new SqlConnection(_connectionString))
        {
            conn.Open();  // Opens connection
            // ... database operations
            // Connection automatically closes when 'using' block exits
        }
    }
}
```

**Key Points:**
- Uses `SqlConnection` class from `Microsoft.Data.SqlClient`
- Connection string includes: Server name, Database name, Authentication method
- `using` statement ensures connection is properly closed/disposed
- Connection is opened when needed and closed automatically"

### Q8: Why do you use 'using' statement for database connections?
**Answer:**
"The `using` statement ensures:
1. **Automatic Disposal**: Connection is automatically closed when block exits, even if an exception occurs
2. **Resource Management**: Prevents connection leaks
3. **Best Practice**: Recommended by Microsoft for database connections

Without `using`:
```csharp
SqlConnection conn = new SqlConnection(_connectionString);
conn.Open();
// If exception occurs here, connection might not close
conn.Close();  // Might not execute
```

With `using`:
```csharp
using(SqlConnection conn = new SqlConnection(_connectionString))
{
    conn.Open();
    // Even if exception occurs, connection is automatically closed
}
```"

### Q9: Explain your connection string parameters.
**Answer:**
```csharp
@"Server=DREAMER; Database=liftDemo; Trusted_Connection=True; TrustServerCertificate=True;"
```

**Parameters:**
- **Server=DREAMER**: Name of SQL Server instance (DREAMER is the computer/server name)
- **Database=liftDemo**: Name of the database to connect to
- **Trusted_Connection=True**: Uses Windows Authentication (current user's credentials)
- **TrustServerCertificate=True**: Bypasses certificate validation (for development/local servers)

**Alternative options:**
- Could use SQL Server Authentication: `User Id=sa; Password=password;`
- Could use local server: `Server=(localdb)\MSSQLLocalDB;`"

---

## 4. CRUD OPERATIONS

### Q10: List all CRUD operations in your project.
**Answer:**
"I implemented all four CRUD operations in `DBContext.cs`:

**C - CREATE (Insert)**:
```csharp
public void InsertLogsIntoDB(DataTable dt)
{
    string insertQuery = @"Insert into logs (LogTime, EventDescription) 
                          values (@Time, @Log)";
    // Uses SqlDataAdapter to insert data
}
```

**R - READ (Select)**:
```csharp
public void loadLogsFromDB(DataTable dt, DataGridView dataGridView)
{
    string query = @"Select LogTime, EventDescription from logs 
                    order by LogTime desc";
    // Fills DataTable and displays in DataGridView
}
```

**U - UPDATE**: 
- Not implemented in this project (logs are typically not updated, only inserted/deleted)

**D - DELETE**:
```csharp
// Delete single record
public void DeleteLogFromDB(DateTime logTime, string eventDescription)
{
    string deleteQuery = @"DELETE FROM logs WHERE LogTime = @LogTime 
                          AND EventDescription = @EventDescription";
}

// Delete all records
public void DeleteAllLogs()
{
    string deleteQuery = @"DELETE FROM logs";
}
```"

### Q11: Explain how you perform INSERT operation.
**Answer:**
```csharp
public void InsertLogsIntoDB(DataTable dt)
{
    try
    {
        using(SqlConnection conn = new SqlConnection(_connectionString))
        {
            string insertQuery = @"Insert into logs (LogTime, EventDescription) 
                                  values (@Time, @Log)";
            
            using(SqlDataAdapter adapter = new SqlDataAdapter())
            {
                // Create insert command
                adapter.InsertCommand = new SqlCommand(insertQuery, conn);
                
                // Add parameters (prevents SQL injection)
                adapter.InsertCommand.Parameters.Add("@Time", SqlDbType.DateTime, 0, "LogTime");
                adapter.InsertCommand.Parameters.Add("@Log", SqlDbType.VarChar, 30, "EventDescription");
                
                conn.Open();
                adapter.Update(dt);  // Executes insert
            }
        }
    }
    catch(Exception ex)
    {
        MessageBox.Show("Error saving logs to DB: " + ex.Message);
    }
}
```

**Key Points:**
- Uses parameterized queries (`@Time`, `@Log`) to prevent SQL injection
- Uses `SqlDataAdapter.Update()` to insert from DataTable
- Error handling with try-catch block"

### Q12: How do you perform SELECT operation?
**Answer:**
```csharp
public void loadLogsFromDB(DataTable dt, DataGridView dataGridView)
{
    string query = @"Select LogTime, EventDescription from logs 
                    order by LogTime desc";
    
    try
    {
        using(SqlConnection conn = new SqlConnection(_connectionString))
        {
            using(SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
            {
                dt.Rows.Clear();  // Clear existing data
                adapter.Fill(dt);  // Fill DataTable from database
                
                dataGridView.Rows.Clear();
                
                // Populate DataGridView from DataTable
                foreach (DataRow row in dt.Rows)
                {
                    string currentTime = Convert.ToDateTime(row["LogTime"]).ToString("hh:mm:ss");
                    string events = row["EventDescription"].ToString();
                    dataGridView.Rows.Add(currentTime, events);
                }
            }
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show("Error loading logs from DB: " + ex.Message);
    }
}
```

**Process:**
1. SQL query selects data ordered by LogTime descending (newest first)
2. `SqlDataAdapter.Fill()` loads data into DataTable
3. Loop through DataTable rows and populate DataGridView"

### Q13: Explain DELETE operations in your code.
**Answer:**
"I have two delete operations:

**1. Delete Single Record**:
```csharp
public void DeleteLogFromDB(DateTime logTime, string eventDescription)
{
    using(SqlConnection conn = new SqlConnection(_connectionString))
    {
        conn.Open();
        string deleteQuery = @"DELETE FROM logs 
                              WHERE LogTime = @LogTime 
                              AND EventDescription = @EventDescription";
        
        using(SqlCommand cmd = new SqlCommand(deleteQuery, conn))
        {
            // Parameterized query for security
            cmd.Parameters.Add("@LogTime", SqlDbType.DateTime).Value = logTime;
            cmd.Parameters.Add("@EventDescription", SqlDbType.VarChar, 30).Value = eventDescription;
            
            int rowsAffected = cmd.ExecuteNonQuery();
            if (rowsAffected > 0)
            {
                MessageBox.Show("Log entry deleted successfully.");
            }
        }
    }
}
```

**2. Delete All Records**:
```csharp
public void DeleteAllLogs()
{
    using (SqlConnection conn = new SqlConnection(_connectionString))
    using (SqlCommand cmd = new SqlCommand("DELETE FROM logs", conn))
    {
        conn.Open();
        cmd.ExecuteNonQuery();  // Executes delete without WHERE clause
    }
}
```

**Key Points:**
- Uses parameterized queries for security
- `ExecuteNonQuery()` returns number of rows affected
- Both operations have error handling"

---

## 5. VALIDATION

### Q14: Where do you implement validation in your code?
**Answer:**
"I implement validation in several places:

**1. Position Validation (in btnOpen_Click)**:
```csharp
private void btnOpen_Click(object sender, EventArgs e)
{
    bool isAtTop = lift.IsAtTop();
    bool isAtBottom = lift.IsAtBottom();
    
    // VALIDATION: Only allow opening if lift is at a floor
    if (!isAtTop && !isAtBottom)
    {
        logEvents("Cannot open doors - lift is moving!");
        return;  // Exit if validation fails
    }
    // ... rest of code
}
```

**2. State Validation**:
```csharp
// Check if state allows the operation
if (lift._CurrentState is DoorOpeningState || lift._CurrentState is DoorOpenState)
{
    // Operation allowed
}
else
{
    logEvents("Cannot open doors - lift is moving!");
}
```

**3. Row Selection Validation (in button4_Click)**:
```csharp
private void button4_Click(object sender, EventArgs e)
{
    // VALIDATION: Check if row is selected
    if (dataGridViewLogs.SelectedRows.Count == 0)
    {
        MessageBox.Show("Please select a row to delete.");
        return;
    }
    
    // VALIDATION: Check if data is valid
    string displayedTime = selectedRow.Cells[0].Value?.ToString() ?? "";
    string eventDescription = selectedRow.Cells[1].Value?.ToString() ?? "";
    
    if (string.IsNullOrEmpty(displayedTime) || string.IsNullOrEmpty(eventDescription))
    {
        MessageBox.Show("Invalid row selected.");
        return;
    }
}
```"

### Q15: How do you validate lift position?
**Answer:**
```csharp
// In Lift.cs
public bool IsAtTop()
{
    return MainElevator.Top <= 50;  // Near top of form (within 50 pixels)
}

public bool IsAtBottom()
{
    return MainElevator.Bottom >= FormSize - 50;  // Near bottom (within 50 pixels)
}

// Usage in Form1.cs
private void btnOpen_Click(object sender, EventArgs e)
{
    bool isAtTop = lift.IsAtTop();
    bool isAtBottom = lift.IsAtBottom();
    
    // VALIDATION: Must be at a floor to open doors
    if (!isAtTop && !isAtBottom)
    {
        logEvents("Cannot open doors - lift is moving!");
        return;
    }
}
```

**Validation Logic:**
- Checks if lift is within 50 pixels of top or bottom
- Prevents door operations when lift is moving between floors
- Ensures safety - doors can only open when lift is at a floor"

### Q16: Show validation for database operations.
**Answer:**
```csharp
// In DeleteLogFromDB method
public void DeleteLogFromDB(DateTime logTime, string eventDescription)
{
    try
    {
        // ... database operations
        int rowsAffected = cmd.ExecuteNonQuery();
        
        // VALIDATION: Check if delete was successful
        if (rowsAffected > 0)
        {
            MessageBox.Show("Log entry deleted successfully.");
        }
        else
        {
            MessageBox.Show("Log entry not found in database.");
        }
    }
    catch (Exception ex)
    {
        // VALIDATION: Error handling
        MessageBox.Show("Error deleting log from DB: " + ex.Message);
    }
}
```

**Validations:**
- Checks `rowsAffected` to verify operation success
- Try-catch blocks validate that operations don't crash the application
- Error messages inform user of validation failures"

---

## 6. BUSINESS LOGIC / MIDDLEWARE / API

### Q17: Where is your business logic implemented?
**Answer:**
"Business logic is implemented in the `Lift` class and state classes:

**1. Lift Class (Business Logic Core)**:
```csharp
// In Lift.cs
public void MovingUp()
{
    _CurrentState.MovingUp(this);  // Delegates to current state
}

public void MovingDown()
{
    _CurrentState.MovingDown(this);
}

public bool IsAtTop()
{
    return MainElevator.Top <= 50;  // Business rule: within 50 pixels
}
```
  
**2. State Classes (Business Rules)**:
```csharp
// In DoorClosedState.cs
public void MovingUp(Lift lift)
{
    // Business logic: When doors closed, can move up
    lift.SetState(new MovingUpState());
    lift.LiftTimer.Start();
}

// In MovingUpState.cs
public void MovingUp(Lift lift)
{
    // Business logic: Actually move lift up
    if(lift.MainElevator.Top > 0)
    {
        lift.MainElevator.Top -= lift.LiftSpeed;
    }
    else
    {
        // Business logic: When reached top, open doors
        lift.SetState(new DoorOpeningState());
    }
}
```

**Separation:**
- **UI Layer**: `Form1.cs` - handles user interface
- **Business Logic Layer**: `Lift.cs` and state classes - handles rules
- **Data Access Layer**: `DBContext.cs` - handles database operations"

### Q18: Explain the middleware/business logic flow.
**Answer:**
```
User Action (UI Layer)
    ↓
Form1.btnUp_Click() - User clicks button
    ↓
lift.MovingUp() - Business Logic Layer (Lift class)
    ↓
_CurrentState.MovingUp(this) - Delegates to current state
    ↓
DoorClosedState.MovingUp() - Business Logic (State class)
    ↓
Business Rules Applied:
    - Check if doors are closed ✓
    - Change state to MovingUpState
    - Start timer
    ↓
Timer ticks → MovingUpState.MovingUp() - Different business logic
    ↓
Business Rules Applied:
    - Move lift up
    - Check if reached destination
    - If yes, change state to DoorOpeningState
    ↓
Data Layer: logEvents() → DBContext.InsertLogsIntoDB()
```

**Business Logic Rules:**
1. Doors must be closed before movement
2. Lift can only move when in correct state
3. Doors open automatically when lift reaches floor
4. State transitions follow specific rules"

### Q19: How does your business logic prevent invalid operations?
**Answer:**
"Business logic enforces rules through state-based behavior:

**Rule 1: Cannot move while doors are open**
```csharp
// In DoorOpenState.cs
public void MovingUp(Lift lift)
{
    // Business rule: Close doors first
    lift.SetState(new DoorClosingState());
}
```

**Rule 2: Cannot change direction while moving**
```csharp
// In MovingUpState.cs
public void MovingDown(Lift lift)
{
    // Business rule: Cannot change direction
    // Do Nothing - Cannot change direction while moving
}
```  

**Rule 3: Doors can only open at floors**
```csharp
// In Form1.cs
if (!isAtTop && !isAtBottom)
{
    logEvents("Cannot open doors - lift is moving!");
    return;  // Business rule enforced
}
```

**Rule 4: State transitions are controlled**
- Each state knows what transitions are allowed
- Invalid transitions are prevented by state design"

---

## 7. DATA FLOW

### Q20: Trace the data flow when a user clicks "Up" button.
**Answer:**
```
1. USER ACTION (UI Layer)
   User clicks "Up" button
   ↓
2. EVENT HANDLER (UI Layer)
   Form1.btnUp_Click(object sender, EventArgs e)
   ↓
3. BUSINESS LOGIC CALL (Business Layer)
   lift.MovingUp()
   ↓
4. STATE DELEGATION (Business Layer)
   _CurrentState.MovingUp(this)
   ↓
5. STATE LOGIC (Business Layer)
   DoorClosedState.MovingUp(Lift lift)
   - Business rule: Doors closed, can move
   - State change: lift.SetState(new MovingUpState())
   - Action: lift.LiftTimer.Start()
   ↓
6. TIMER EVENT (UI Layer)
   liftTimer_Tick() event fires
   ↓
7. MOVEMENT LOGIC (Business Layer)
   MovingUpState.MovingUp(Lift lift)
   - Move lift: lift.MainElevator.Top -= lift.LiftSpeed
   - Check position: if (lift.MainElevator.Top <= 0)
   - State change: lift.SetState(new DoorOpeningState())
   ↓
8. DATA LOGGING (Data Layer)
   logEvents("Lift is going up!!!")
   ↓
9. DATABASE OPERATION (Data Layer)
   DBContext.InsertLogsIntoDB(DataTable dt)
   - Creates SQL connection
   - Executes INSERT query
   - Saves to database
   ↓
10. UI UPDATE (UI Layer)
    dataGridViewLogs.Rows.Insert(0, currentTime, message)
    - Displays log in DataGridView
```

### Q21: Explain data flow for loading logs from database.
**Answer:**
```
1. FORM LOAD EVENT (UI Layer)
   Form1_Load(object sender, EventArgs e)
   ↓
2. BUSINESS LOGIC CALL (Business Layer)
   dBContext.loadLogsFromDB(dt, dataGridViewLogs)
   ↓
3. DATABASE CONNECTION (Data Layer)
   SqlConnection conn = new SqlConnection(_connectionString)
   conn.Open()
   ↓
4. SQL QUERY EXECUTION (Data Layer)
   SELECT LogTime, EventDescription FROM logs ORDER BY LogTime DESC
   ↓
5. DATA RETRIEVAL (Data Layer)
   SqlDataAdapter.Fill(dt)
   - Fills DataTable with database records
   ↓
6. DATA TRANSFORMATION (Data Layer)
   foreach (DataRow row in dt.Rows)
   {
       string currentTime = Convert.ToDateTime(row["LogTime"]).ToString("hh:mm:ss");
       string events = row["EventDescription"].ToString();
   }
   ↓
7. UI POPULATION (UI Layer)
   dataGridViewLogs.Rows.Add(currentTime, events)
   - Displays data in DataGridView
```

### Q22: Show data flow for delete operation.
**Answer:**
```
1. USER ACTION (UI Layer)
   User selects row and clicks "Delete" button
   ↓
2. VALIDATION (UI Layer)
   button4_Click() validates:
   - Is row selected? ✓
   - Is data valid? ✓
   ↓
3. DATA MATCHING (Business Layer)
   Find matching row in DataTable:
   foreach (DataRow row in dt.Rows)
   {
       if (rowTime == displayedTime && rowEvent == eventDescription)
           matchedRow = row;
   }
   ↓
4. DATABASE DELETE (Data Layer)
   dBContext.DeleteLogFromDB(logTime, eventDescription)
   - SQL: DELETE FROM logs WHERE LogTime = @LogTime AND EventDescription = @EventDescription
   - ExecuteNonQuery()
   ↓
5. MEMORY UPDATE (Business Layer)
   matchedRow.Delete()  // Remove from DataTable
   dt.AcceptChanges()
   ↓
6. UI UPDATE (UI Layer)
   dataGridViewLogs.Rows.Remove(selectedRow)
   - Remove from DataGridView
   ↓
7. LOGGING (Data Layer)
   logEvents("Log entry deleted: " + eventDescription)
   - Logs the deletion action
```

---

## 8. COMMENTS

### Q23: Show examples of good comments in your code.
**Answer:**
```csharp
// Example 1: Constructor comment explaining initial state
public Lift(Button mainElevator, int liftSpeed, int formSize, 
           System.Windows.Forms.Timer liftTimer, 
           System.Windows.Forms.Timer liftTimerDown)
{
    MainElevator = mainElevator;
    LiftSpeed = liftSpeed;
    FormSize = formSize;
    LiftTimer = liftTimer;
    _CurrentState = new DoorClosedState(); // Start with doors closed (ready state)
    LiftTimerDown = liftTimerDown;
}

// Example 2: Business logic comment
private void btnOpen_Click(object sender, EventArgs e)
{
    // Check lift position and use appropriate doors
    bool isAtTop = lift.IsAtTop();
    bool isAtBottom = lift.IsAtBottom();
    
    // Only allow opening if lift is at a floor
    if (!isAtTop && !isAtBottom)
    {
        logEvents("Cannot open doors - lift is moving!");
        return;
    }
    
    // Use state pattern for door opening
    lift.OpenDoor();
}

// Example 3: State transition comment
// In MovingUpState.cs
public void MovingUp(Lift lift)
{
    if(lift.MainElevator.Top > 0)
    {
        lift.MainElevator.Top -= lift.LiftSpeed;
    }
    else
    {
        // Reached top - stop moving and automatically open top doors
        lift.LiftTimer.Stop();
        lift.MainElevator.Top = 0; // Ensure we're exactly at top
        
        // Transition to door opening state
        lift.SetState(new DoorOpeningState());
    }
}

// Example 4: Database operation comment
// In DBContext.cs
public void InsertLogsIntoDB(DataTable dt)
{
    try
    {
        using(SqlConnection conn = new SqlConnection(_connectionString))
        {
            string insertQuery = @"Insert into logs (LogTime, EventDescription) 
                                  values (@Time, @Log)";
            // Uses parameterized query to prevent SQL injection
        }
    }
    catch(Exception ex)
    {
        MessageBox.Show("Error saving logs to DB: " + ex.Message);
    }
}
```

### Q24: Why are comments important in your code?
**Answer:**
"Comments help:

1. **Explain Complex Logic**: State transitions and business rules are explained
2. **Document State Behavior**: Comments explain what each state does
3. **Security Documentation**: Comments explain why parameterized queries are used
4. **Code Maintenance**: Future developers (or myself) can understand the code quickly
5. **Educational Value**: Shows understanding of concepts like State Pattern

**Example of helpful comment:**
```csharp
// Use state pattern for door opening
lift.OpenDoor();
// This comment explains WHY we're using state pattern, not just WHAT we're doing
```

**Best Practices I Follow:**
- Comment WHY, not WHAT (code should be self-explanatory)
- Comment complex business logic
- Comment state transitions
- Comment security measures (SQL injection prevention)"

### Q25: Show how you document your code structure.
**Answer:**
```csharp
// Example: Well-documented method
/// <summary>
/// Deletes a specific log entry from the database
/// </summary>
/// <param name="logTime">The DateTime of the log entry to delete</param>
/// <param name="eventDescription">The event description to match</param>
public void DeleteLogFromDB(DateTime logTime, string eventDescription)
{
    try
    {
        // Establish connection
        using(SqlConnection conn = new SqlConnection(_connectionString))
        {
            conn.Open();
            
            // Parameterized query to prevent SQL injection
            string deleteQuery = @"DELETE FROM logs 
                                  WHERE LogTime = @LogTime 
                                  AND EventDescription = @EventDescription";
            
            using(SqlCommand cmd = new SqlCommand(deleteQuery, conn))
            {
                // Add parameters
                cmd.Parameters.Add("@LogTime", SqlDbType.DateTime).Value = logTime;
                cmd.Parameters.Add("@EventDescription", SqlDbType.VarChar, 30).Value = eventDescription;
                
                // Execute and check result
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Log entry deleted successfully.");
                }
            }
        }
    }
    catch (Exception ex)
    {
        // Error handling
        MessageBox.Show("Error deleting log from DB: " + ex.Message);
    }
}
```

"Comments explain:
- What the method does
- Why parameterized queries are used (security)
- What each step accomplishes
- Error handling approach"

---

## Quick Reference Summary

### OOPS
- **Encapsulation**: Private fields, public methods
- **Abstraction**: ILiftState interface, method abstraction
- **Inheritance**: Form1 : Form, State classes : ILiftState
- **Polymorphism**: Runtime polymorphism via state objects

### Design Patterns
- **Pattern**: State Design Pattern
- **Components**: Interface, Concrete States, Context, Client
- **Files**: ILiftState.cs, 7 state classes, Lift.cs, Form1.cs

### DBMS Connection
- **Class**: DBContext
- **Method**: SqlConnection with connection string
- **Best Practice**: Using statement for automatic disposal

### CRUD Operations
- **Create**: InsertLogsIntoDB()
- **Read**: loadLogsFromDB()
- **Update**: Not implemented (logs are append-only)
- **Delete**: DeleteLogFromDB(), DeleteAllLogs()

### Validation
- Position validation (IsAtTop, IsAtBottom)
- State validation (check current state)
- Row selection validation
- Database operation validation (rowsAffected)

### Business Logic
- Lift class: Core business logic
- State classes: Business rules for each state
- Separation: UI, Business Logic, Data Access layers

### Data Flow
- User Action → Event Handler → Business Logic → State Logic → Database → UI Update

### Comments
- Explain WHY, not WHAT
- Document state transitions
- Explain security measures
- Comment complex business logic


