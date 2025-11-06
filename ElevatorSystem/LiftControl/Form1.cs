using LiftControl;
using LiftControl.concreteClass;
using LiftControl.Context;
using System.Data;

namespace LiftControl
{
    /// <summary>
    /// Main WinForms UI hosting the lift controls and delegating actions to the lift context
    /// and its states. Also logs user-visible events to the database.
    /// </summary>
    public partial class Form1 : Form
    {

        // Removed old boolean flags - now using state pattern
        int doorOpenMaxWidth;
        int doorSpped = 10;
        int liftSpeed = 20;

        DataTable dt = new DataTable();

        DBContext dBContext = new DBContext();

        // Pending travel requests queued while doors are closing
        bool pendingMoveUp = false;
        bool pendingMoveDown = false;

        private Lift lift;
        public Form1()
        {
            InitializeComponent();

            lift = new Lift(btnLift, liftSpeed, this.ClientSize.Height, liftTimer, liftTimerDown);

            doorOpenMaxWidth = btnLift.Width / 2 - 10;

            // Set door properties in lift context
            lift.SetDoorProperties(leftDoor, rightDoor, topleftdoor, toprightdoor,
                doorTimer, doorTimerUp, doorSpped, doorOpenMaxWidth, this);

            dataGridViewLogs.ColumnCount = 2;
            dataGridViewLogs.Columns[0].Name = "Time";
            dataGridViewLogs.Columns[1].Name = "Events";

            // Make Events column use remaining width; Time fits to content
            dataGridViewLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewLogs.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells; // Time
            dataGridViewLogs.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;           // Events
            dataGridViewLogs.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewLogs.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            dt.Columns.Add("LogTime");
            dt.Columns.Add("EventDescription");

        }

        /// <summary>
        /// Appends a timestamped message to the in-memory buffer, updates the grid (newest first),
        /// and persists the additions to the database.
        /// </summary>
        private void logEvents(string message)
        {
            string currentTime = DateTime.Now.ToString("hh:mm:ss");

            dt.Rows.Add(currentTime, message);

            // Show newest first in the grid
            if (dataGridViewLogs.Rows.Count == 0)
            {
                dataGridViewLogs.Rows.Add(currentTime, message);
            }
            else
            {
                dataGridViewLogs.Rows.Insert(0, currentTime, message);
            }

            dBContext.InsertLogsIntoDB(dt);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            // Use state pattern - state will handle door closing if needed
            lift.MovingUp();

            // If state allows movement, it will start the timer
            if (lift._CurrentState is MovingUpState)
            {
                logEvents("Lift is going up!!!");
            }
            else
            {
                logEvents("Lift cannot move - doors must be closed first!");
            }
        }

        private void btnDown_Click(object sender, EventArgs e)
        {
            // Use state pattern - state will handle door closing if needed
            lift.MovingDown();

            // If state allows movement, it will start the timer
            if (lift._CurrentState is MovingDownState)
            {
                logEvents("Lift is going down!!");
            }
            else
            {
                logEvents("Lift cannot move - doors must be closed first!");
            }
        }

        // Drives upward movement while in MovingUpState
        private void liftTimer_Tick(object sender, EventArgs e)
        {
            lift.MovingUp();

            //if (isMovingUp)
            //{
            //	if (btnLift.Top > 0)
            //	{
            //		btnLift.Top -= liftSpeed;
            //	}
            //	else
            //	{
            //		liftTimer.Stop();
            //	}
            //}

            //if (isMovingDown)
            //{
            //	if (btnLift.Bottom < this.ClientSize.Height)
            //	{
            //		btnLift.Top += liftSpeed;
            //	}
            //	else
            //	{
            //		liftTimer.Stop();
            //	}
            //}
        }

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

            // Check if we're in a state that allows opening
            if (lift._CurrentState is DoorOpeningState || lift._CurrentState is DoorOpenState)
            {
                if (isAtTop && doorTimerUp != null)
                {
                    doorTimerUp.Start();
                    logEvents("Top door is opening!!!");
                }
                else if (isAtBottom && doorTimer != null)
                {
                    doorTimer.Start();
                    logEvents("Bottom door is opening!!!");
                }
            }
            else
            {
                logEvents("Cannot open doors - lift is moving!");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // Check lift position and use appropriate doors
            bool isAtTop = lift.IsAtTop();
            bool isAtBottom = lift.IsAtBottom();

            // Only allow closing if lift is at a floor
            if (!isAtTop && !isAtBottom)
            {
                logEvents("Cannot close doors - lift is moving!");
                return;
            }

            // Use state pattern for door closing
            lift.CloseDoor();

            // Check if we're in a state that allows closing
            if (lift._CurrentState is DoorClosingState)
            {
                if (isAtTop && doorTimerUp != null)
                {
                    doorTimerUp.Start();
                    logEvents("Top door is closing!!!");
                }
                else if (isAtBottom && doorTimer != null)
                {
                    doorTimer.Start();
                    logEvents("Bottom door is closing!!!");
                }
            }
            else
            {
                logEvents("Cannot close doors - lift is moving or doors are already closed!");
            }
        }

        private void doorTimer_Tick(Object sender, EventArgs e)
        {
            // Use state pattern to handle door animation
            if (lift._CurrentState is DoorOpeningState)
            {
                DoorOpeningState.HandleDoorOpening(lift);
            }
            else if (lift._CurrentState is DoorClosingState)
            {
                DoorClosingState.HandleDoorClosing(lift);

                // After closing, kick off any pending movement requests from bottom
                if (lift._CurrentState is DoorClosedState)
                {
                    if (pendingMoveUp)
                    {
                        pendingMoveUp = false;
                        lift.MovingUp();
                        if (lift._CurrentState is MovingUpState)
                        {
                            logEvents("Lift is goiing up!!!");
                        }
                    }
                    else if (pendingMoveDown)
                    {
                        pendingMoveDown = false;
                        lift.MovingDown();
                        if (lift._CurrentState is MovingDownState)
                        {
                            logEvents("Lift is going down!!!");
                        }
                    }
                }
            }
            else
            {
                doorTimer.Stop();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dBContext.loadLogsFromDB(dt, dataGridViewLogs);
        }

        // Drives downward movement while in MovingDownState
        private void liftTimerDown_Tick(object sender, EventArgs e)
        {
            lift.MovingDown();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void Open_Up_Click(object sender, EventArgs e)
        {
            // Top door open button - only works when lift is at top
            if (!lift.IsAtTop())
            {
                logEvents("Cannot open top doors - lift is not at top floor!");
                return;
            }

            // Use state pattern for door opening
            lift.OpenDoor();

            // Check if we're in a state that allows opening
            if (lift._CurrentState is DoorOpeningState || lift._CurrentState is DoorOpenState)
            {
                if (doorTimerUp != null)
                {
                    doorTimerUp.Start();
                    logEvents("UP Door is opening!!!");
                }
            }
            else
            {
                logEvents("Cannot open doors - lift is moving!");
            }
        }

        private void Close_Up_Click(object sender, EventArgs e)
        {
            // Top door close button - only works when lift is at top
            if (!lift.IsAtTop())
            {
                logEvents("Cannot close top doors - lift is not at top floor!");
                return;
            }

            // Use state pattern for door closing
            lift.CloseDoor();

            // Check if we're in a state that allows closing
            if (lift._CurrentState is DoorClosingState)
            {
                if (doorTimerUp != null)
                {
                    doorTimerUp.Start();
                    logEvents("UP Door is closing!!!");
                }
            }
            else
            {
                logEvents("Cannot close doors - lift is moving or doors are already closed!");
            }
        }

        private void doorTimerUp_Tick(object sender, EventArgs e)
        {
            // Use state pattern to handle door animation for top doors
            if (lift._CurrentState is DoorOpeningState)
            {
                DoorOpeningState.HandleDoorOpening(lift);
            }
            else if (lift._CurrentState is DoorClosingState)
            {
                DoorClosingState.HandleDoorClosing(lift);

                // After closing, kick off any pending movement requests from top
                if (lift._CurrentState is DoorClosedState)
                {
                    if (pendingMoveDown)
                    {
                        pendingMoveDown = false;
                        lift.MovingDown();
                        if (lift._CurrentState is MovingDownState)
                        {
                            logEvents("Lift is moving down!!!");
                        }
                    }
                    else if (pendingMoveUp)
                    {
                        pendingMoveUp = false;
                        lift.MovingUp();
                        if (lift._CurrentState is MovingUpState)
                        {
                            logEvents("Lift is moving up!!!");
                        }
                    }
                }
            }
            else
            {
                doorTimerUp.Stop();
            }
        }

        private void topleftdoor_Click(object sender, EventArgs e)
        {

        }

        // Added to satisfy designer reference if present
        private void button2_Click(object sender, EventArgs e)
        {
            // No-op: legacy event handler placeholder
        }

        private void top_lift_call_Click(object sender, EventArgs e)
        {
            // If already at top, just open doors
            if (lift.IsAtTop())
            {
                lift.OpenDoor();
                if (lift._CurrentState is DoorOpeningState || lift._CurrentState is DoorOpenState)
                {
                    if (doorTimerUp != null) doorTimerUp.Start();
                    logEvents("UP Door id opening!!");
                }
                return;
            }

            // We are at bottom (or in-between) → request move up
            if (lift._CurrentState is DoorOpenState || lift._CurrentState is DoorOpeningState)
            {
                pendingMoveUp = true;
                lift.CloseDoor();
                if (doorTimer != null) doorTimer.Start();
                logEvents("Door is shutting");
            }
            else if (lift._CurrentState is DoorClosedState)
            {
                lift.MovingUp();
                if (lift._CurrentState is MovingUpState)
                {
                    logEvents("Lift is moving up");
                }
            }
            else if (lift._CurrentState is DoorClosingState)
            {
                pendingMoveUp = true; // will start after close completes
            }
        }

        private void bottom_lift_call_Click(object sender, EventArgs e)
        {
            // If already at bottom, just open doors
            if (lift.IsAtBottom())
            {
                lift.OpenDoor();
                if (lift._CurrentState is DoorOpeningState || lift._CurrentState is DoorOpenState)
                {
                    if (doorTimer != null) doorTimer.Start();
                    logEvents("Door is opening");
                }
                return;
            }

            // We are at top (or in-between) → request move down
            if (lift._CurrentState is DoorOpenState || lift._CurrentState is DoorOpeningState)
            {
                pendingMoveDown = true;
                lift.CloseDoor();
                if (doorTimerUp != null) doorTimerUp.Start();
                logEvents("UP Door is closingg!!!");
            }
            else if (lift._CurrentState is DoorClosedState)
            {
                lift.MovingDown();
                if (lift._CurrentState is MovingDownState)
                {
                    logEvents("Lift is moving down");
                }
            }
            else if (lift._CurrentState is DoorClosingState)
            {
                pendingMoveDown = true; // will start after close completes
            }
        }

        private void dataGridViewLogs_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            // Clear all logs from DB
            dBContext.DeleteAllLogs();

            // Clear UI and in-memory table
            dataGridViewLogs.Rows.Clear();
            dt.Rows.Clear();
            dt.AcceptChanges();

            logEvents("All logs cleared");
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLift_Click(object sender, EventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridViewLogs.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to delete.");
                return;
            }

            DataGridViewRow selectedRow = dataGridViewLogs.SelectedRows[0];
            string displayedTime = selectedRow.Cells[0].Value?.ToString() ?? "";
            string eventDescription = selectedRow.Cells[1].Value?.ToString() ?? "";

            if (string.IsNullOrEmpty(displayedTime) || string.IsNullOrEmpty(eventDescription))
            {
                MessageBox.Show("Invalid row selected.");
                return;
            }

            DataRow matchedRow = null;
            foreach (DataRow row in dt.Rows)
            {
                string rowTime = Convert.ToDateTime(row["LogTime"]).ToString("hh:mm:ss");
                string rowEvent = row["EventDescription"].ToString();

                if (rowTime == displayedTime && rowEvent == eventDescription)
                {
                    matchedRow = row;
                    break;
                }
            }

            if (matchedRow == null)
            {
                MessageBox.Show("Could not find matching log entry in database.");
                return;
            }

            DateTime logTime = Convert.ToDateTime(matchedRow["LogTime"]);
            dBContext.DeleteLogFromDB(logTime, eventDescription);
            matchedRow.Delete();
            dataGridViewLogs.Rows.Remove(selectedRow);
            dt.AcceptChanges();
            logEvents("Log entry deleted: " + eventDescription);

        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            // Clear all logs from the database
            dBContext.DeleteAllLogs();

            // Clear UI and in-memory buffer
            dataGridViewLogs.Rows.Clear();
            dt.Rows.Clear();
            dt.AcceptChanges();

            MessageBox.Show("All logs cleared.");
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
