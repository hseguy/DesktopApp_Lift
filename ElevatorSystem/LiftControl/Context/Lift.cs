using LiftControl.concreteClass;
using LiftControl.stateInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

	namespace LiftControl.Context
{
    /// Lift context that holds UI elements  , current state and delegates behavior to the current state.
    internal class Lift
	{
       
        public ILiftState _CurrentState;

		public Button MainElevator;
		public int LiftSpeed;
		public int FormSize;
		public System.Windows.Forms.Timer LiftTimer;
		public System.Windows.Forms.Timer LiftTimerDown;

		// Door properties
		public Button LeftDoorBottom;
		public Button RightDoorBottom;
		public Button LeftDoorTop;
		public Button RightDoorTop;
		public System.Windows.Forms.Timer DoorTimer;
		public System.Windows.Forms.Timer DoorTimerTop;
		public int DoorSpeed;
		public int DoorOpenMaxWidth;
		public Form Form;


		/// Creates a new lift context.
	
		public Lift(Button mainElevator, int liftSpeed, int formSize, System.Windows.Forms.Timer liftTimer, System.Windows.Forms.Timer liftTimerDown)
		{
			MainElevator = mainElevator;
			LiftSpeed = liftSpeed;
			FormSize = formSize;
			LiftTimer = liftTimer;
			// Start in a ready-to-move state with doors closed
			_CurrentState = new DoorClosedState();
			LiftTimerDown = liftTimerDown;
		}

		/// Injects door controls and animation parameters.
		public void SetDoorProperties(Button leftDoorBottom, Button rightDoorBottom, Button leftDoorTop, Button rightDoorTop, 
			System.Windows.Forms.Timer doorTimer, System.Windows.Forms.Timer doorTimerTop, int doorSpeed, int doorOpenMaxWidth, Form form)
		{
			LeftDoorBottom = leftDoorBottom;
			RightDoorBottom = rightDoorBottom;
			LeftDoorTop = leftDoorTop;
			RightDoorTop = rightDoorTop;
			DoorTimer = doorTimer;
			DoorTimerTop = doorTimerTop;
			DoorSpeed = doorSpeed;
			DoorOpenMaxWidth = doorOpenMaxWidth;
			Form = form;
		}


		/// Transitions the lift to a new state.
		public void SetState(ILiftState state)
		{
			_CurrentState = state;
		}

		/// Delegates moving up to the current state.
		public void MovingUp()
		{
			_CurrentState.MovingUp(this);
		}

		/// Delegates moving down to the current state.

		public void MovingDown()
		{
			_CurrentState.MovingDown(this);
		}


		/// Delegates opening doors to the current state.
		public void OpenDoor()
		{
			_CurrentState.OpenDoor(this);
		}

		/// Delegates closing doors to the current state.
		public void CloseDoor()
		{
			_CurrentState.CloseDoor(this);
		}

		/// Indicates whether the lift is at (or near) the top floor.
		public bool IsAtTop()
		{
			return MainElevator.Top <= 50;
		}

		/// Indicates whether the lift is at (or near) the bottom floor.
		public bool IsAtBottom()
		{
			return MainElevator.Bottom >= FormSize - 50;
		}
	}
}
