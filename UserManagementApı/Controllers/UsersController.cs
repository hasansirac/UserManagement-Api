using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Http;
using UserManagementApi.Models;

namespace UserManagementApi.Controllers
{
    public class UsersController : ApiController
    {
        [HttpGet]
        [Route("api/users")]
        public List<User> GetUsers()
        {
            List<User> users = new List<User>();

            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = "SELECT * FROM Users";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    users.Add(new User
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Username = reader["Username"].ToString(),
                        Password = reader["Password"].ToString(),
                        FirstName = reader["FirstName"].ToString(),
                        LastName = reader["LastName"].ToString(),
                        Email = reader["Email"].ToString(),
                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                    });
                }
            }

            return users;
        }

        [HttpPost]
        [Route("api/users")]
        public IHttpActionResult CreateUser([FromBody] CreateUserRequest request)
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

                return Ok("User created successfully");
            }
        }

        [HttpPut]
        [Route("api/users/{id}")]
        public IHttpActionResult UpdateUser(int id, [FromBody] UpdateUserRequest request)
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

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = @"UPDATE Users
                                 SET Username=@Username,
                                     Password=@Password,
                                     FirstName=@FirstName,
                                     LastName=@LastName,
                                     Email=@Email
                                 WHERE Id=@Id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", request.Username);
                cmd.Parameters.AddWithValue("@Password", request.Password);
                cmd.Parameters.AddWithValue("@FirstName", request.FirstName);
                cmd.Parameters.AddWithValue("@LastName", request.LastName);
                cmd.Parameters.AddWithValue("@Email", request.Email);
                cmd.Parameters.AddWithValue("@Id", id);

                int affectedRows = cmd.ExecuteNonQuery();

                if (affectedRows > 0)
                {
                    return Ok("User updated successfully");
                }
                else
                {
                    return BadRequest("User not found");
                }
            }
        }

        [HttpDelete]
        [Route("api/users/{id}")]
        public IHttpActionResult DeleteUser(int id)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = "DELETE FROM Users WHERE Id=@Id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                int affectedRows = cmd.ExecuteNonQuery();

                if (affectedRows > 0)
                {
                    return Ok("User deleted successfully");
                }
                else
                {
                    return BadRequest("User not found");
                }
            }
        }
    }
}