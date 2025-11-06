using LiftControl;
using LiftControl.Context;
using LiftControl.stateInterface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiftControl.concreteClass
{
	
	/// State indicating doors are fully open

	internal class DoorOpenState : ILiftState
	{
		public void MovingUp(Lift lift)
		{
			// Cannot move while doors are open - close doors first
			lift.SetState(new DoorClosingState());
		}

		public void MovingDown(Lift lift)
		{
			// Cannot move while doors are open - close doors first
			lift.SetState(new DoorClosingState());
		}

		public void OpenDoor(Lift lift)
		{
			// Already open, do nothing
		}

		public void CloseDoor(Lift lift)
		{
			// Change to closing state
			lift.SetState(new DoorClosingState());
		}
	}
}


