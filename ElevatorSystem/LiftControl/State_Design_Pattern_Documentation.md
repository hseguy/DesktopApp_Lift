# State Design Pattern Implementation in Lift Control System

## Overview
This document shows how the State Design Pattern is implemented in your Lift Control System.

---

## 1. INTERFACE CLASS (Abstraction Layer)
**Location:** `stateInterface/ILiftState.cs`

**Purpose:** Defines the abstraction for all lift states with four core operations.

```csharp
namespace LiftControl.stateInterface
{
    internal interface ILiftState
    {
        void MovingUp(Lift lift);      // Abstract method for moving up
        void MovingDown(Lift lift);    // Abstract method for moving down
        void OpenDoor(Lift lift);      // Abstract method for opening doors
        void CloseDoor(Lift lift);     // Abstract method for closing doors
    }
}
```

**Key Points:**
- ✅ Defines the contract (abstraction) for all states
- ✅ All states must implement these 4 methods
- ✅ No implementation details here - just the interface

---

## 2. CONCRETE CLASSES (Implementation Layer)
**Location:** `concreteClass/*.cs`

**Purpose:** Each concrete class implements the `ILiftState` interface with specific behavior.

### Concrete State Classes:
1. **DoorClosedState.cs** - When doors are closed (ready state)
2. **DoorClosingState.cs** - When doors are closing
3. **DoorOpeningState.cs** - When doors are opening
4. **DoorOpenState.cs** - When doors are open
5. **MovingUpState.cs** - When lift is moving up
6. **MovingDownState.cs** - When lift is moving down
7. **IdleState.cs** - When lift is idle

### Example: MovingUpState.cs
```csharp
namespace LiftControl.concreteClass
{
    internal class MovingUpState : ILiftState
    {
        public void MovingUp(Lift lift)
        {
            // CONCRETE IMPLEMENTATION: Move lift up
            if(lift.MainElevator.Top > 0)
            {
                lift.MainElevator.Top -= lift.LiftSpeed;
            }
            else
            {
                // Transition to door opening state
                lift.SetState(new DoorOpeningState());
            }
        }

        public void MovingDown(Lift lift)
        {
            // Cannot change direction while moving
        }

        public void OpenDoor(Lift lift)
        {
            // Cannot open doors while moving
        }

        public void CloseDoor(Lift lift)
        {
            // Cannot close doors while moving
        }
    }
}
```

### Example: DoorClosedState.cs
```csharp
namespace LiftControl.concreteClass
{
    internal class DoorClosedState : ILiftState
    {
        public void MovingUp(Lift lift)
        {
            // CONCRETE IMPLEMENTATION: Change to moving up state
            lift.SetState(new MovingUpState());
            lift.LiftTimer.Start();
        }

        public void MovingDown(Lift lift)
        {
            // CONCRETE IMPLEMENTATION: Change to moving down state
            lift.SetState(new MovingDownState());
            lift.LiftTimerDown.Start();
        }

        public void OpenDoor(Lift lift)
        {
            // CONCRETE IMPLEMENTATION: Change to opening state
            lift.SetState(new DoorOpeningState());
            lift.DoorTimer.Start();
        }

        public void CloseDoor(Lift lift)
        {
            // Already closed, do nothing
        }
    }
}
```

**Key Points:**
- ✅ Each concrete class implements all 4 methods from interface
- ✅ Each state has different behavior for the same operations
- ✅ States can transition to other states using `lift.SetState()`

---

## 3. CONTEXT CLASS (State Storage)
**Location:** `Context/Lift.cs`

**Purpose:** Stores the current state and delegates operations to the current state.

```csharp
namespace LiftControl.Context
{
    internal class Lift
    {
        // STATE STORAGE: Current state is stored here
        public ILiftState _CurrentState;

        // Properties for lift functionality
        public Button MainElevator;
        public int LiftSpeed;
        // ... other properties

        public Lift(Button mainElevator, int liftSpeed, int formSize, 
                   System.Windows.Forms.Timer liftTimer, 
                   System.Windows.Forms.Timer liftTimerDown)
        {
            // Initialize with DoorClosedState (initial state)
            _CurrentState = new DoorClosedState();
        }

        // STATE TRANSITION METHOD
        public void SetState(ILiftState state)
        {
            _CurrentState = state;  // Change state stored here
        }

        // DELEGATION METHODS: Delegate to current state
        public void MovingUp()
        {
            _CurrentState.MovingUp(this);  // Delegate to current state
        }

        public void MovingDown()
        {
            _CurrentState.MovingDown(this);  // Delegate to current state
        }

        public void OpenDoor()
        {
            _CurrentState.OpenDoor(this);  // Delegate to current state
        }

        public void CloseDoor()
        {
            _CurrentState.CloseDoor(this);  // Delegate to current state
        }
    }
}
```

**Key Points:**
- ✅ `_CurrentState` stores the current state (e.g., `MovingUpState`, `DoorClosedState`)
- ✅ `SetState()` method changes the state
- ✅ Delegation methods call the current state's implementation
- ✅ When `_CurrentState = new DoorClosedState()`, lift is in DoorClosedState
- ✅ When `_CurrentState = new MovingUpState()`, lift is in MovingUpState

---

## 4. CLIENT CODE (UI Component)
**Location:** `Form1.cs`

**Purpose:** User interface that triggers state changes when buttons are pressed.

```csharp
namespace LiftControl
{
    public partial class Form1 : Form
    {
        private Lift lift;  // Context object

        public Form1()
        {
            InitializeComponent();
            // Create context object with initial state (DoorClosedState)
            lift = new Lift(btnLift, liftSpeed, this.ClientSize.Height, 
                          liftTimer, liftTimerDown);
        }

        // CLIENT CODE: User presses "Up" button
        private void btnUp_Click(object sender, EventArgs e)
        {
            // Client calls context method
            lift.MovingUp();
            
            // Check current state after operation
            if (lift._CurrentState is MovingUpState)
            {
                logEvents("Lift is going up!!!");
            }
            else
            {
                logEvents("Lift cannot move - doors must be closed first!");
            }
        }

        // CLIENT CODE: User presses "Down" button
        private void btnDown_Click(object sender, EventArgs e)
        {
            lift.MovingDown();
            
            if (lift._CurrentState is MovingDownState)
            {
                logEvents("Lift is going down!!");
            }
        }

        // CLIENT CODE: User presses "Open" button
        private void btnOpen_Click(object sender, EventArgs e)
        {
            lift.OpenDoor();  // Client calls context method
        }

        // CLIENT CODE: User presses "Close" button
        private void btnClose_Click(object sender, EventArgs e)
        {
            lift.CloseDoor();  // Client calls context method
        }
    }
}
```

**Key Points:**
- ✅ UI buttons are the client code
- ✅ Client doesn't know about concrete states - only calls `lift.MovingUp()`, etc.
- ✅ Client interacts with context (`Lift` class), not directly with states
- ✅ State changes happen automatically based on current state

---

## Flow Diagram

```
User Clicks Button (Client)
         ↓
    Form1.btnUp_Click()
         ↓
    lift.MovingUp() (Context)
         ↓
    _CurrentState.MovingUp(this) (Current State)
         ↓
    MovingUpState.MovingUp() (Concrete Implementation)
         ↓
    lift.SetState(new DoorOpeningState()) (State Transition)
         ↓
    _CurrentState = new DoorOpeningState() (State Changed)
```

---

## State Transitions Example

```
Initial State: DoorClosedState
    ↓
User clicks "Up" button
    ↓
DoorClosedState.MovingUp() → Sets state to MovingUpState
    ↓
Current State: MovingUpState
    ↓
Timer ticks → MovingUpState.MovingUp() → Moves lift up
    ↓
Lift reaches top → Sets state to DoorOpeningState
    ↓
Current State: DoorOpeningState
    ↓
Door animation completes → Sets state to DoorOpenState
    ↓
Current State: DoorOpenState
```

---

## Summary

| Component | File | Purpose |
|-----------|------|---------|
| **1. Interface** | `ILiftState.cs` | Defines abstraction (MovingUp, MovingDown, OpenDoor, CloseDoor) |
| **2. Concrete Classes** | `MovingUpState.cs`, `DoorClosedState.cs`, etc. | Implements specific behavior for each state |
| **3. Context** | `Lift.cs` | Stores current state (`_CurrentState`) and delegates operations |
| **4. Client** | `Form1.cs` | UI buttons that trigger state changes |

---

## Benefits of This Pattern

✅ **Flexible**: Easy to add new states (e.g., EmergencyState, MaintenanceState)
✅ **Maintainable**: Each state's behavior is isolated in its own class
✅ **No if-else chains**: State behavior is determined by the current state object
✅ **Single Responsibility**: Each state class handles one state's behavior
✅ **Open/Closed Principle**: Open for extension (new states), closed for modification



