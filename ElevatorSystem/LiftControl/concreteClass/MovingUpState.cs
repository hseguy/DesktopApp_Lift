using LiftControl.stateInterface;
using LiftControl.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiftControl.concreteClass
{
	/// State while the lift is moving upward. Disallows direction changes and door operations
	/// until the lift reaches the top and transitions to a door state.
	internal class MovingUpState : ILiftState
	{
		public void MovingDown(Lift lift)
		{
		}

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
				
				// Start door opening animation for top doors
				if (lift.DoorTimerTop != null && lift.LeftDoorTop != null && lift.RightDoorTop != null)
				{
					lift.DoorTimerTop.Start();
				}
			}
		}

		public void OpenDoor(Lift lift)
		{
			// Cannot open doors while moving - doors will open automatically when lift stops
		}

		public void CloseDoor(Lift lift)
		{
			// Cannot close doors while moving
		}
	}
}
