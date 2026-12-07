using System.Data;
using FeedbackApi.Models;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;

namespace FeedbackApi.Data;

// All database work goes through FEEDBACK_PACKAGE (project requirement).
public class FeedbackRepository
{
    private readonly string _connectionString;

    public FeedbackRepository(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("OracleDb")!;
    }

    // ---------- Shared helpers (Person 1) ----------

    private OracleConnection OpenConnection()
    {
        var conn = new OracleConnection(_connectionString);
        conn.Open();
        return conn;
    }

    private static OracleCommand CreateCommand(OracleConnection conn, string procedureName)
    {
        return new OracleCommand($"FEEDBACK_PACKAGE.{procedureName}", conn)
        {
            CommandType = CommandType.StoredProcedure,
            BindByName = true // without this, Oracle binds by position and parameters get mixed up
        };
    }

    private static Feedback MapFeedback(OracleDataReader r) => new Feedback
    {
        FeedbackId   = Convert.ToInt32(r["FEEDBACK_ID"]),
        CustomerName = r["CUSTOMER_NAME"].ToString()!,
        Subject      = r["SUBJECT"].ToString()!,
        Description  = r["DESCRIPTION"].ToString()!,
        Rating       = Convert.ToInt32(r["RATING"]),
        FeedbackDate = Convert.ToDateTime(r["FEEDBACK_DATE"]),
        Status       = r["STATUS"].ToString()!
    };

    // Reads a NUMBER OUT parameter (Oracle returns it as OracleDecimal)
    private static int ReadIntOut(OracleParameter p) => ((OracleDecimal)p.Value).ToInt32();

    // ---------- Person 2: GET_ALL_FEEDBACK + GET_FEEDBACK_BY_ID ----------

    public List<Feedback> GetAll()
    {
        // TODO: p_result as OracleDbType.RefCursor (Output), ExecuteReader, MapFeedback on each row
        throw new NotImplementedException();
    }

    public Feedback? GetById(int id)
    {
        // TODO: p_feedback_id (Input) + p_result RefCursor; return null if no row
        throw new NotImplementedException();
    }

    // ---------- Person 3: ADD_FEEDBACK + UPDATE_FEEDBACK ----------

    public int Add(FeedbackRequest f)
    {
        // TODO: inputs p_customer_name..p_status (null -> DBNull.Value), output p_feedback_id
        // return ReadIntOut(outParam)
        throw new NotImplementedException();
    }

    public int Update(int id, FeedbackRequest f)
    {
        // TODO: same inputs + p_feedback_id, output p_rows_updated; return rows updated
        throw new NotImplementedException();
    }

    // ---------- Person 4: DELETE_FEEDBACK ----------

    public int Delete(int id)
    {
        // TODO: p_feedback_id (Input), p_rows_deleted (Output); return rows deleted
        throw new NotImplementedException();
    }
}
