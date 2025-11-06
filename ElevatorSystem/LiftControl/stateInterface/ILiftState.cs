using LiftControl.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiftControl.stateInterface
{
	
	// Defines the abstraction for all lift states with four core operations.

    internal interface ILiftState
	{
		/// Handles the action to move the lift upward for the current state.
		void MovingUp(Lift lift);    //abstract method
        /// Handles the action to move the lift downward for the current state.
        void MovingDown(Lift lift);
		/// Handles the action to open the doors for the current state
		void OpenDoor(Lift lift);
		/// Handles the action to close the doors for the current state.
		void CloseDoor(Lift lift);
	}
}
