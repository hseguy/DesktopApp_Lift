# OOP Principles in Lift Control System

This document shows how the four fundamental OOP principles are implemented in your code.

---

## 1. ENCAPSULATION (Data Hiding)

**Definition:** Binding data and methods together, hiding internal implementation details from outside access.

### Examples in Your Code:

#### A. DBContext Class - Private Field
**File:** `DBContext.cs`

```csharp
public class DBContext
{
    // ENCAPSULATION: Private field - connection string is hidden
    private string _connectionString = @"Server=DREAMER; Database=liftDemo; ...";
    
    // ENCAPSULATION: Public methods expose functionality, hide implementation
    public void InsertLogsIntoDB(DataTable dt)
    {
        // Implementation details are hidden
        // User doesn't need to know how database connection works
    }
    
    public void loadLogsFromDB(DataTable dt, DataGridView dataGridView)
    {
        // Implementation details are hidden
    }
}
```

**Key Points:**
- ✅ `_connectionString` is private - cannot be accessed from outside the class
- ✅ Public methods (`InsertLogsIntoDB`, `loadLogsFromDB`) provide controlled access
- ✅ Internal database operations are hidden from users of this class

#### B. Form1 Class - Private Fields
**File:** `Form1.cs`

```csharp
public partial class Form1 : Form
{
    // ENCAPSULATION: Private fields - data is hidden
    private Lift lift;                    // Lift object is private
    private DBContext dBContext;          // DBContext is private
    private DataTable dt;                 // DataTable is private
    
    // ENCAPSULATION: Private helper methods
    private void logEvents(string message)
    {
        // Implementation details hidden
    }
    
    // ENCAPSULATION: Public event handlers (public but controlled access)
    private void btnUp_Click(object sender, EventArgs e)
    {
        // Only this class can directly access 'lift'
    }
}
```

**Key Points:**
- ✅ Private fields (`lift`, `dBContext`, `dt`) are hidden from other classes
- ✅ Methods control how data is accessed and modified
- ✅ Internal state is protected from external modification

#### C. Lift Class - Controlled Access
**File:** `Context/Lift.cs`

```csharp
internal class Lift
{
    // ENCAPSULATION: State is stored internally
    public ILiftState _CurrentState;
    
    // ENCAPSULATION: Properties are public but controlled
    public Button MainElevator;
    public int LiftSpeed;
    
    // ENCAPSULATION: Public methods control state changes
    public void SetState(ILiftState state)
    {
        _CurrentState = state;  // Controlled state change
    }
    
    // ENCAPSULATION: Methods hide implementation details
    public void MovingUp()
    {
        _CurrentState.MovingUp(this);  // Delegation hides details
    }
}
```

**Key Points:**
- ✅ State is stored internally in `_CurrentState`
- ✅ `SetState()` method provides controlled way to change state
- ✅ Internal state management is hidden from clients

---

## 2. ABSTRACTION (Hiding Implementation Details)

**Definition:** Showing only essential features and hiding unnecessary details.

### Examples in Your Code:

#### A. Interface Abstraction
**File:** `stateInterface/ILiftState.cs`

```csharp
namespace LiftControl.stateInterface
{
    // ABSTRACTION: Interface defines WHAT operations are available
    // Hides HOW they are implemented
    internal interface ILiftState
    {
        void MovingUp(Lift lift);      // Abstract - what it does
        void MovingDown(Lift lift);    // Abstract - what it does
        void OpenDoor(Lift lift);      // Abstract - what it does
        void CloseDoor(Lift lift);     // Abstract - what it does
    }
}
```




















































**Key Points:**
- ✅ Interface shows WHAT operations are available
- ✅ Hides HOW each state implements these operations
- ✅ Client code doesn't need to know implementation details

#### B. Method Abstraction in Lift Class
**File:** `Context/Lift.cs`

```csharp
internal class Lift
{
    // ABSTRACTION: Clients don't need to know about current state
    // They just call MovingUp() and it works
    public void MovingUp()
    {
        _CurrentState.MovingUp(this);  // Implementation is abstracted
    }
    
    public void MovingDown()
    {
        _CurrentState.MovingDown(this);  // Implementation is abstracted
    }
    
    // ABSTRACTION: Helper methods hide complexity
    public bool IsAtTop()
    {
        return MainElevator.Top <= 50;  // Hides positioning logic
    }
}
```

**Key Points:**
- ✅ `MovingUp()` method hides state management complexity
- ✅ Client doesn't need to know which state is active
- ✅ Implementation details are abstracted away

#### C. DBContext Abstraction
**File:** `DBContext.cs`

```csharp
public class DBContext
{
    // ABSTRACTION: Database operations are abstracted
    public void InsertLogsIntoDB(DataTable dt)
    {
        // User doesn't need to know:
        // - How to create SQL connection
        // - How to write SQL queries
        // - How to handle errors
        // They just call the method
    }
    
    public void DeleteAllLogs()
    {
        // Implementation details (SQL, connection, error handling) are hidden
    }
}
```

**Key Points:**
- ✅ Database complexity is abstracted
- ✅ User just calls methods without knowing SQL details
- ✅ Error handling and connection management are hidden

---

## 3. INHERITANCE (Code Reusability)

**Definition:** A class inherits properties and methods from another class.

### Examples in Your Code:

#### A. Form1 Inherits from Form
**File:** `Form1.cs`

```csharp
// INHERITANCE: Form1 inherits from Form class
public partial class Form1 : Form
{
    // Form1 automatically gets all Form properties and methods:
    // - ClientSize, Size, Location (properties)
    // - Show(), Hide(), Close() (methods)
    // - Load, Paint, Click (events)
    
    public Form1()
    {
        InitializeComponent();  // Inherited method
        // Can use: this.ClientSize, this.Size, etc.
    }
}
```

**Key Points:**
- ✅ `Form1 : Form` means Form1 inherits from Form class
- ✅ Form1 gets all Form properties and methods automatically
- ✅ No need to rewrite common UI functionality

#### B. State Classes Implement Interface
**File:** `concreteClass/DoorClosedState.cs`

```csharp
// INHERITANCE: DoorClosedState implements ILiftState interface
internal class DoorClosedState : ILiftState
{
    // Must implement all methods from ILiftState interface
    public void MovingUp(Lift lift) { }
    public void MovingDown(Lift lift) { }
    public void OpenDoor(Lift lift) { }
    public void CloseDoor(Lift lift) { }
}
```

**Key Points:**
- ✅ `: ILiftState` means class implements interface (contract inheritance)
- ✅ All state classes inherit the same interface contract
- ✅ Ensures all states have the same operations available

---

## 4. POLYMORPHISM (One Interface, Multiple Implementations)

**Definition:** Same interface but different implementations based on the object type.

### Examples in Your Code:

#### A. Runtime Polymorphism via Interface
**File:** `Context/Lift.cs` and State Classes

```csharp
// POLYMORPHISM: _CurrentState can be any state implementing ILiftState
internal class Lift
{
    public ILiftState _CurrentState;  // Can hold any state object
    
    public void MovingUp()
    {
        // POLYMORPHISM: Same call, different behavior based on current state
        _CurrentState.MovingUp(this);  
        // If _CurrentState is DoorClosedState → one behavior
        // If _CurrentState is MovingUpState → different behavior
        // If _CurrentState is DoorOpenState → another behavior
    }
}
```

**Example Behavior:**

```csharp
// When _CurrentState = new DoorClosedState()
lift.MovingUp();  
// → DoorClosedState.MovingUp() executes
// → Changes state to MovingUpState and starts timer

// When _CurrentState = new MovingUpState()
lift.MovingUp();  
// → MovingUpState.MovingUp() executes
// → Actually moves the lift up

// When _CurrentState = new DoorOpenState()
lift.MovingUp();  
// → DoorOpenState.MovingUp() executes
// → Changes state to DoorClosingState
```

**Key Points:**
- ✅ Same method call (`lift.MovingUp()`) produces different behavior
- ✅ Behavior depends on which state object is stored in `_CurrentState`
- ✅ Runtime polymorphism - decision made at runtime

#### B. Interface Polymorphism
**File:** Multiple State Classes

```csharp
// All these classes implement ILiftState interface
// But each has DIFFERENT implementation

// DoorClosedState implementation
internal class DoorClosedState : ILiftState
{
    public void MovingUp(Lift lift)
    {
        // Implementation: Change to MovingUpState
        lift.SetState(new MovingUpState());
        lift.LiftTimer.Start();
    }
}

// MovingUpState implementation
internal class MovingUpState : ILiftState
{
    public void MovingUp(Lift lift)
    {
        // DIFFERENT Implementation: Actually move lift up
        if(lift.MainElevator.Top > 0)
        {
            lift.MainElevator.Top -= lift.LiftSpeed;
        }
    }
}

// DoorOpenState implementation
internal class DoorOpenState : ILiftState
{
    public void MovingUp(Lift lift)
    {
        // DIFFERENT Implementation: Close doors first
        lift.SetState(new DoorClosingState());
    }
}
```

**Key Points:**
- ✅ Same interface (`ILiftState`) with method `MovingUp()`
- ✅ Different classes provide different implementations
- ✅ Polymorphism allows treating all states the same way

#### C. Polymorphism in Client Code
**File:** `Form1.cs`

```csharp
private void btnUp_Click(object sender, EventArgs e)
{
    // POLYMORPHISM: Same method call, different behavior
    lift.MovingUp();
    
    // POLYMORPHISM: Check type at runtime
    if (lift._CurrentState is MovingUpState)
    {
        // If current state is MovingUpState
        logEvents("Lift is going up!!!");
    }
    else
    {
        // If current state is something else (DoorOpenState, etc.)
        logEvents("Lift cannot move - doors must be closed first!");
    }
}
```

**Key Points:**
- ✅ Client code doesn't need to know which state is active
- ✅ Same method call works for all states
- ✅ Behavior is determined at runtime (polymorphism)

---

## Summary Table

| OOP Principle | Example | Location | Benefit |
|---------------|---------|----------|---------|
| **Encapsulation** | Private `_connectionString` in DBContext | `DBContext.cs` | Data protection, controlled access |
| **Encapsulation** | Private `lift` field in Form1 | `Form1.cs` | Internal state protection |
| **Abstraction** | `ILiftState` interface | `ILiftState.cs` | Hides implementation details |
| **Abstraction** | `MovingUp()` method in Lift | `Lift.cs` | Hides state management complexity |
| **Inheritance** | `Form1 : Form` | `Form1.cs` | Code reuse, inherits UI functionality |
| **Inheritance** | State classes `: ILiftState` | `concreteClass/*.cs` | Contract inheritance, ensures consistency |
| **Polymorphism** | `_CurrentState.MovingUp()` | `Lift.cs` | Different behavior based on state |
| **Polymorphism** | Multiple state implementations | `concreteClass/*.cs` | Same interface, different behaviors |

---

## Real-World Example Flow

```
User clicks "Up" button
    ↓
[ENCAPSULATION] Form1.btnUp_Click() - private method
    ↓
[ABSTRACTION] lift.MovingUp() - hides implementation details
    ↓
[POLYMORPHISM] _CurrentState.MovingUp(this) - different behavior based on state
    ↓
If _CurrentState = DoorClosedState:
    → DoorClosedState.MovingUp() executes
    → Changes state to MovingUpState
    ↓
If _CurrentState = MovingUpState:
    → MovingUpState.MovingUp() executes
    → Actually moves lift up
```

---

## Benefits Demonstrated

✅ **Encapsulation**: 
- Data is protected from unauthorized access
- Internal implementation can be changed without affecting clients
- Example: Can change database connection string without affecting Form1

✅ **Abstraction**:
- Simplifies complex operations
- Client code is easier to understand
- Example: `lift.MovingUp()` is simple, but handles complex state management

✅ **Inheritance**:
- Code reuse - no need to rewrite common functionality
- Consistent interface across related classes
- Example: All state classes have same interface

✅ **Polymorphism**:
- Flexibility - same code works with different states
- Extensibility - easy to add new states
- Example: Adding new state doesn't require changing client code

---

## Code Examples Summary

### Encapsulation Example:
```csharp
// Private field - hidden from outside
private string _connectionString = @"...";

// Public method - controlled access
public void InsertLogsIntoDB(DataTable dt) { }
```

### Abstraction Example:
```csharp
// Interface - shows what, hides how
interface ILiftState {
    void MovingUp(Lift lift);
}

// Method - hides complexity
public void MovingUp() {
    _CurrentState.MovingUp(this);
}
```

### Inheritance Example:
```csharp
// Class inheritance
public partial class Form1 : Form { }

// Interface implementation
internal class DoorClosedState : ILiftState { }
```

### Polymorphism Example:
```csharp
// Same interface, different implementations
_CurrentState.MovingUp(this);
// Behavior depends on which state object is stored
```



