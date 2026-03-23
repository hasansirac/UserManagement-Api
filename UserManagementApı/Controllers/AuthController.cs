using System.Configuration;
using System.Data.SqlClient;
using System.Web.Http;
using UserManagementApi.Models;

namespace UserManagementApi.Controllers
{
    public class AuthController : ApiController
    {
        [HttpPost]
        [Route("api/auth/register")]
        public IHttpActionResult Register([FromBody] RegisterRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request body is empty.");
            }

            if (string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Password) ||
                string.IsNullOrWhiteSpace(request.FirstName) ||
                string.IsNullOrWhiteSpace(request.LastName) ||
                string.IsNullOrWhiteSpace(request.Email))
            {
                return BadRequest("All fields are required.");
            }

            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string query = @"INSERT INTO Users 
                             (Username, Password, FirstName, LastName, Email, CreatedDate)
                             VALUES
                             (@Username, @Password, @FirstName, @LastName, @Email, GETDATE())";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Username", request.Username);
                    cmd.Parameters.AddWithValue("@Password", request.Password);
                    cmd.Parameters.AddWithValue("@FirstName", request.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", request.LastName);
                    cmd.Parameters.AddWithValue("@Email", request.Email);

                    cmd.ExecuteNonQuery();
                }

                return Ok("Register successful");
            }
            catch (SqlException ex)
            {
                return BadRequest("SQL Error: " + ex.Message);
            }
        }

        [HttpPost]
        [Route("api/auth/login")]
        public IHttpActionResult Login([FromBody] LoginRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request body is empty.");
            }

            if (string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest("Username and Password are required.");
            }

            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = "SELECT COUNT(*) FROM Users WHERE Username=@Username AND Password=@Password";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", request.Username);
                cmd.Parameters.AddWithValue("@Password", request.Password);

                int result = (int)cmd.ExecuteScalar();

                if (result > 0)
                {
                    return Ok("Login successful");
                }
                else
                {
                    return BadRequest("Invalid username or password");
                }
            }
        }
    }
        }
    
