using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LiftControl
{
	/// Minimal data-access helper for persisting and reading log entries.
	/// Uses ADO.NET; not intended as a general-purpose ORM.
	public class DBContext
	{
    string _connectionString = @"Server=DREAMER; Database=liftDemo; Trusted_Connection=True; TrustServerCertificate=True;";

		/// Inserts rows from the provided DataTable into the logs table.
		/// Expects columns: LogTime (DateTime), EventDescription (string up to 30 chars).
		public void InsertLogsIntoDB(DataTable dt)
		{
			try
			{
				using(SqlConnection conn = new SqlConnection(_connectionString))
				{
					string insertQuery = @"Insert into logs (LogTime, EventDescription) values (@Time, @Log)";

					using(SqlDataAdapter adapter = new SqlDataAdapter())
					{
						adapter.InsertCommand = new SqlCommand(insertQuery, conn);
						adapter.InsertCommand.Parameters.Add("@Time", SqlDbType.DateTime, 0, "LogTime");
						adapter.InsertCommand.Parameters.Add("@Log", SqlDbType.VarChar, 30, "EventDescription"); // truncated if longer

						conn.Open();

						adapter.Update(dt);
					}
				}
			}
			catch(Exception ex)
			{
				MessageBox.Show("Error saving logs to DB: " + ex.Message);
			}
		}

		
		/// Loads logs from the database into the provided DataTable and DataGridView,
		/// newest first.
		
		public void loadLogsFromDB(DataTable dt, DataGridView dataGridView)
		{
			string query = @"Select LogTime, EventDescription from logs order by LogTime desc";

			try
			{
				using(SqlConnection conn = new SqlConnection(_connectionString))
				{
					using(SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
					{
						dt.Rows.Clear();
						adapter.Fill(dt);

						dataGridView.Rows.Clear();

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

		/// Deletes a specific log entry matching both timestamp and description.
		public void DeleteLogFromDB(DateTime logTime, string eventDescription)
		{
			try
			{
				using(SqlConnection conn = new SqlConnection(_connectionString))
				{
					conn.Open();
					string deleteQuery = @"DELETE FROM logs WHERE LogTime = @LogTime AND EventDescription = @EventDescription";
					
					using(SqlCommand cmd = new SqlCommand(deleteQuery, conn))
					{
						cmd.Parameters.Add("@LogTime", SqlDbType.DateTime).Value = logTime;
						cmd.Parameters.Add("@EventDescription", SqlDbType.VarChar, 30).Value = eventDescription;
						
						int rowsAffected = cmd.ExecuteNonQuery();
						if (rowsAffected > 0)
						{
							MessageBox.Show("Log entry deleted successfully.");
						}
						else
						{
							MessageBox.Show("Log entry not found in database.");
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error deleting log from DB: " + ex.Message);
			}
		}

		/// <summary>
		/// Deletes all rows from the logs table.
		/// </summary>
		public void DeleteAllLogs()
		{
			try
			{
				using (SqlConnection conn = new SqlConnection(_connectionString))
				using (SqlCommand cmd = new SqlCommand("DELETE FROM logs", conn))
				{
					conn.Open();
					cmd.ExecuteNonQuery();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error clearing logs: " + ex.Message);
			}
		}
	}
}
