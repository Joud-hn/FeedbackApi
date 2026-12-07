using Dapper;
using FeedbackManagement.Core.Common;
using FeedbackManagement.Core.DTOs;
using FeedbackManagement.Core.Models;
using FeedbackManagement.Core.Repository;
using System.Data;

namespace FeedbackManagement.Infra.Repository
{
    public class FeedbackRepository : IFeedbackRepository
    {
        private readonly IDbContext dbContext;

        static FeedbackRepository()
        {
            // Lets Dapper map FEEDBACK_ID -> FeedbackId, CUSTOMER_NAME -> CustomerName, ...
            DefaultTypeMap.MatchNamesWithUnderscores = true;
        }

        public FeedbackRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        // Oracle may return OUT NUMBER values as decimal or OracleDecimal; this handles both
        private static int ToInt(object value) => Convert.ToInt32(value.ToString());

        // ---------- Person 2: GET_ALL_FEEDBACK + GET_FEEDBACK_BY_ID ----------

        public List<Feedback> GetAllFeedback()
        {
            // TODO: same as GetAllDepartments in the ERP project, but Query<Feedback>
            // string query = "FEEDBACK_PACKAGE.GET_ALL_FEEDBACK";
            throw new NotImplementedException();
        }

        public Feedback? GetFeedbackById(int feedbackId)
        {
            // TODO: DynamicParameters with p_feedback_id (Input), Query<Feedback>, then FirstOrDefault()
            // string query = "FEEDBACK_PACKAGE.GET_FEEDBACK_BY_ID";
            throw new NotImplementedException();
        }

        // ---------- Person 3: ADD_FEEDBACK + UPDATE_FEEDBACK ----------

        public int AddFeedback(FeedbackRequestDTO feedback)
        {
            // TODO: inputs p_customer_name, p_subject, p_description, p_rating, p_feedback_date, p_status
            //       output: parameter.Add("p_feedback_id", dbType: DbType.Int32, direction: ParameterDirection.Output);
            //       Execute(...), then return ToInt(parameter.Get<object>("p_feedback_id"));
            // string query = "FEEDBACK_PACKAGE.ADD_FEEDBACK";
            throw new NotImplementedException();
        }

        public int UpdateFeedback(int feedbackId, FeedbackRequestDTO feedback)
        {
            // TODO: same inputs + p_feedback_id, output p_rows_updated; return ToInt(...)
            // string query = "FEEDBACK_PACKAGE.UPDATE_FEEDBACK";
            throw new NotImplementedException();
        }

        // ---------- Person 4: DELETE_FEEDBACK ----------

        public int DeleteFeedback(int feedbackId)
        {
            // TODO: p_feedback_id (Input), p_rows_deleted (Output); return ToInt(...)
            // string query = "FEEDBACK_PACKAGE.DELETE_FEEDBACK";
            throw new NotImplementedException();
        }
    }
}
