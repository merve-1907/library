using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace LibraryOtomation
{
	/// <summary>
	/// Information about a signed-in user (Users + Roles tables).
	/// </summary>
	public class UserInfo
	{
		public int UserId { get; set; }
		public string FullName { get; set; }
		public string Email { get; set; }
		public int RoleId { get; set; }
		public string RoleName { get; set; }
		public int MemberRuleId { get; set; }
		public bool MustChangePassword { get; set; }
	}

	/// <summary>
	/// All database connection and query code lives here.
	/// Every method opens and closes its own connection and uses parameterized SQL.
	/// </summary>
	internal static partial class DatabaseFunctions
	{
		private const string ConnectionStringName = "LibraryDb";

		// SQL Server error numbers that mean "could not reach / log in to the database"
		private static readonly int[] ConnectionErrorNumbers = { -2, -1, 2, 53, 4060, 18456 };

		#region Connection

		private static string ConnectionString
		{
			get
			{
				ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[ConnectionStringName];
				if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
					throw new InvalidOperationException("App.config dosyasında '" + ConnectionStringName + "' bağlantı ayarı bulunamadı.");
				return settings.ConnectionString;
			}
		}

		public static SqlConnection GetConnection()
		{
			return new SqlConnection(ConnectionString);
		}

		public static bool TestConnection(out string errorMessage)
		{
			try
			{
				using (SqlConnection connection = GetConnection())
				{
					connection.Open();
				}
				errorMessage = null;
				return true;
			}
			catch (Exception ex)
			{
				errorMessage = GetErrorMessage(ex);
				return false;
			}
		}

		#endregion

		#region Core helpers

		/// <summary>Creates a parameter; null values are sent as DBNull.</summary>
		public static SqlParameter Param(string name, object value)
		{
			return new SqlParameter(name, value ?? DBNull.Value);
		}

		private static SqlCommand CreateCommand(SqlConnection connection, string commandText, CommandType commandType, SqlParameter[] parameters)
		{
			SqlCommand command = new SqlCommand(commandText, connection);
			command.CommandType = commandType;
			if (parameters != null)
				command.Parameters.AddRange(parameters);
			return command;
		}

		private static DataTable Fill(string commandText, CommandType commandType, SqlParameter[] parameters)
		{
			using (SqlConnection connection = GetConnection())
			using (SqlCommand command = CreateCommand(connection, commandText, commandType, parameters))
			using (SqlDataAdapter adapter = new SqlDataAdapter(command))
			{
				DataTable table = new DataTable();
				adapter.Fill(table);
				return table;
			}
		}

		private static int NonQuery(string commandText, CommandType commandType, SqlParameter[] parameters)
		{
			using (SqlConnection connection = GetConnection())
			using (SqlCommand command = CreateCommand(connection, commandText, commandType, parameters))
			{
				connection.Open();
				return command.ExecuteNonQuery();
			}
		}

		/// <summary>Runs a SELECT and returns the result as a DataTable (can be bound to a DataGridView).</summary>
		public static DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
		{
			return Fill(sql, CommandType.Text, parameters);
		}

		/// <summary>Runs INSERT/UPDATE/DELETE and returns the number of affected rows.</summary>
		public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
		{
			return NonQuery(sql, CommandType.Text, parameters);
		}

		/// <summary>Returns the first column of the first row (or null).</summary>
		public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
		{
			using (SqlConnection connection = GetConnection())
			using (SqlCommand command = CreateCommand(connection, sql, CommandType.Text, parameters))
			{
				connection.Open();
				object result = command.ExecuteScalar();
				return result == DBNull.Value ? null : result;
			}
		}

		/// <summary>Runs a stored procedure that returns rows.</summary>
		public static DataTable ExecuteStoredProcedure(string procedureName, params SqlParameter[] parameters)
		{
			return Fill(procedureName, CommandType.StoredProcedure, parameters);
		}

		/// <summary>Runs a stored procedure that does not return rows.</summary>
		public static int ExecuteStoredProcedureNonQuery(string procedureName, params SqlParameter[] parameters)
		{
			return NonQuery(procedureName, CommandType.StoredProcedure, parameters);
		}

		#endregion

		#region Passwords

		/// <summary>
		/// SHA-256 of the UTF-16 bytes, as uppercase hex.
		/// Same result as HASHBYTES('SHA2_256', N'...') in SQL Server, which the seed data uses.
		/// </summary>
		public static string HashPassword(string plainText)
		{
			using (SHA256 sha = SHA256.Create())
			{
				byte[] bytes = sha.ComputeHash(Encoding.Unicode.GetBytes(plainText ?? string.Empty));
				StringBuilder builder = new StringBuilder(bytes.Length * 2);
				foreach (byte b in bytes)
					builder.Append(b.ToString("X2"));
				return builder.ToString();
			}
		}

		private static string NormalizeEmail(string email)
		{
			return (email ?? string.Empty).Trim().ToLowerInvariant();
		}

		#endregion

		#region Authentication / account

		/// <summary>Returns the user if the email/password are correct and the account is active, otherwise null.</summary>
		public static UserInfo Login(string email, string password)
		{
			const string sql = @"SELECT u.UserId, u.FullName, u.Email, u.RoleId, r.RoleName, u.MemberRuleId, u.MustChangePassword
								 FROM dbo.Users u
								 INNER JOIN dbo.Roles r ON u.RoleId = r.RoleId
								 WHERE u.Email = @Email AND u.PasswordHash = @PasswordHash AND u.IsActive = 1";

			DataTable table = ExecuteQuery(sql,
				Param("@Email", NormalizeEmail(email)),
				Param("@PasswordHash", HashPassword(password)));

			if (table.Rows.Count == 0)
				return null;

			DataRow row = table.Rows[0];
			return new UserInfo
			{
				UserId = Convert.ToInt32(row["UserId"]),
				FullName = Convert.ToString(row["FullName"]),
				Email = Convert.ToString(row["Email"]),
				RoleId = Convert.ToInt32(row["RoleId"]),
				RoleName = Convert.ToString(row["RoleName"]),
				MemberRuleId = Convert.ToInt32(row["MemberRuleId"]),
				MustChangePassword = Convert.ToBoolean(row["MustChangePassword"])
			};
		}

		/// <summary>Self-registration with a school e-mail. Returns the new UserId.</summary>
		public static int RegisterMember(string fullName, string email, string password, string studentOrStaffNo = null, string phone = null)
		{
			DataTable table = ExecuteStoredProcedure("dbo.sp_RegisterMember",
				Param("@FullName", fullName),
				Param("@Email", email),
				Param("@PasswordHash", HashPassword(password)),
				Param("@StudentOrStaffNo", studentOrStaffNo),
				Param("@Phone", phone));

			return Convert.ToInt32(table.Rows[0]["NewUserId"]);
		}

		/// <summary>Stores a (hashed) reset code for the user. Sending the code by e-mail is up to the caller.</summary>
		public static void RequestPasswordReset(string email, string code, int validMinutes = 5)
		{
			ExecuteStoredProcedureNonQuery("dbo.sp_RequestPasswordReset",
				Param("@Email", email),
				Param("@CodeHash", HashPassword(code)),
				Param("@ValidMinutes", validMinutes));
		}

		public static void ResetPasswordByCode(string email, string code, string newPassword)
		{
			ExecuteStoredProcedureNonQuery("dbo.sp_ResetPasswordByCode",
				Param("@Email", email),
				Param("@CodeHash", HashPassword(code)),
				Param("@NewPasswordHash", HashPassword(newPassword)));
		}

		/// <summary>Changes e-mail, password and/or phone. Pass null for anything that should not change.</summary>
		public static void UpdateAccountCredentials(int userId, string currentPassword, string newEmail = null, string newPassword = null, string phone = null)
		{
			ExecuteStoredProcedureNonQuery("dbo.sp_UpdateAccountCredentials",
				Param("@UserId", userId),
				Param("@CurrentPasswordHash", HashPassword(currentPassword)),
				Param("@NewEmail", newEmail),
				Param("@NewPasswordHash", string.IsNullOrEmpty(newPassword) ? null : HashPassword(newPassword)),
				Param("@Phone", phone));
		}

		#endregion

		#region Catalog

		public static DataTable GetCategories()
		{
			return ExecuteQuery("SELECT CategoryId, CategoryName, ParentCategoryId FROM dbo.Categories ORDER BY CategoryName");
		}

		/// <summary>Searches title, author, publisher, ISBN/ISSN and barcode. An empty keyword returns everything.</summary>
		public static DataTable SearchCatalog(string keyword)
		{
			return SearchCatalog(keyword, null, null);
		}

		/// <summary>Searches catalog with optional category, resource-type, and Turkish-aware fuzzy keyword filters.</summary>
		public static DataTable SearchCatalog(string keyword, int? categoryId, string resourceType)
		{
			const string sql = @"SELECT * FROM dbo.vw_CatalogSearch
								 WHERE (@CategoryId IS NULL OR CategoryId = @CategoryId)
								   AND (@ResourceType IS NULL OR ResourceType = @ResourceType)
								 ORDER BY Title";

			string normalizedType = string.IsNullOrWhiteSpace(resourceType) ? null : resourceType.Trim();

			SqlParameter categoryParam = new SqlParameter("@CategoryId", SqlDbType.Int);
			categoryParam.Value = categoryId.HasValue ? (object)categoryId.Value : DBNull.Value;

			SqlParameter typeParam = new SqlParameter("@ResourceType", SqlDbType.NVarChar, 30);
			typeParam.Value = normalizedType != null ? (object)normalizedType : DBNull.Value;

			DataTable table = ExecuteQuery(sql, categoryParam, typeParam);
			return FilterByFuzzySearch(table, keyword, "Title", "Author", "Publisher", "ISBN_ISSN", "Barcode", "CategoryName", "ArchiveCode");
		}

		/// <summary>Returns detailed profile and MemberRules limits for the given user.</summary>
		public static DataRow GetUserProfile(int userId)
		{
			const string sql = @"SELECT u.UserId, u.FullName, u.Email, u.StudentOrStaffNo, u.Phone,
										u.RoleId, r.RoleName, u.MemberRuleId, mr.RuleName,
										mr.MaxBookLoans, mr.BookLoanDays, mr.MaxMultimediaLoans, mr.MultimediaLoanDays,
										mr.MaxReserveLoans, mr.ReserveLoanHours, mr.MaxRenewalsPerItem, u.MustChangePassword
								 FROM dbo.Users u
								 INNER JOIN dbo.Roles r ON u.RoleId = r.RoleId
								 INNER JOIN dbo.MemberRules mr ON u.MemberRuleId = mr.MemberRuleId
								 WHERE u.UserId = @UserId";

			DataTable table = ExecuteQuery(sql, Param("@UserId", userId));
			return table.Rows.Count > 0 ? table.Rows[0] : null;
		}

		#endregion

		#region Loans

		public static void CreateLoan(string barcode, int userId, int issuedByUserId)
		{
			ExecuteStoredProcedureNonQuery("dbo.sp_CreateLoan",
				Param("@Barcode", barcode),
				Param("@UserId", userId),
				Param("@IssuedByUserId", issuedByUserId));
		}

		public static void RenewLoan(int loanId, int userId)
		{
			ExecuteStoredProcedureNonQuery("dbo.sp_RenewLoan",
				Param("@LoanId", loanId),
				Param("@UserId", userId));
		}

		public static void ReturnLoan(int loanId, int returnedByUserId, bool isDamaged = false, string damageNote = null)
		{
			ExecuteStoredProcedureNonQuery("dbo.sp_ReturnLoan",
				Param("@LoanId", loanId),
				Param("@ReturnedByUserId", returnedByUserId),
				Param("@IsDamaged", isDamaged),
				Param("@DamageNote", damageNote));
		}

		/// <summary>Active (not returned) loans of a user, including overdue days and calculated late fine.</summary>
		public static DataTable GetActiveLoansByUser(int userId)
		{
			return ExecuteQuery("SELECT * FROM dbo.vw_LoansCalculation WHERE UserId = @UserId AND ReturnDate IS NULL ORDER BY DueDate",
				Param("@UserId", userId));
		}

		public static DataTable GetAllActiveLoans()
		{
			return ExecuteQuery("SELECT * FROM dbo.vw_LoansCalculation WHERE ReturnDate IS NULL ORDER BY DueDate");
		}

		public static DataTable GetLoanHistoryByUser(int userId)
		{
			return ExecuteQuery("SELECT * FROM dbo.vw_LoansCalculation WHERE UserId = @UserId AND ReturnDate IS NOT NULL ORDER BY ReturnDate DESC",
				Param("@UserId", userId));
		}

		#endregion

		#region Fines / reservations

		public static DataTable GetFinesByUser(int userId)
		{
			const string sql = @"SELECT f.FineId, f.LoanId, r.Title, f.FineType, f.LateDays, f.Amount, f.IsPaid, f.PaidAt, f.CreatedAt
								 FROM dbo.Fines f
								 LEFT JOIN dbo.Loans l ON f.LoanId = l.LoanId
								 LEFT JOIN dbo.PhysicalCopies pc ON l.CopyId = pc.CopyId
								 LEFT JOIN dbo.Resources r ON pc.ResourceId = r.ResourceId
								 WHERE f.UserId = @UserId
								 ORDER BY f.CreatedAt DESC";
			return ExecuteQuery(sql, Param("@UserId", userId));
		}

		public static decimal GetUnpaidFineTotal(int userId)
		{
			object result = ExecuteScalar("SELECT SUM(Amount) FROM dbo.Fines WHERE UserId = @UserId AND IsPaid = 0",
				Param("@UserId", userId));
			return result == null ? 0m : Convert.ToDecimal(result);
		}

		public static DataTable GetReservationsByUser(int userId)
		{
			const string sql = @"SELECT rv.ReservationId, rv.ResourceId, r.Title, r.Author, rv.AssignedCopyId,
										rv.ReservedAt, rv.ReadyUntil, rv.Status
								 FROM dbo.Reservations rv
								 INNER JOIN dbo.Resources r ON rv.ResourceId = r.ResourceId
								 WHERE rv.UserId = @UserId
								 ORDER BY rv.ReservedAt DESC";
			return ExecuteQuery(sql, Param("@UserId", userId));
		}

		/// <summary>Creates a queue reservation for a loanable physical resource.</summary>
		public static void CreateReservation(int resourceId, int userId)
		{
			using (SqlConnection connection = GetConnection())
			{
				connection.Open();
				using (SqlTransaction transaction = connection.BeginTransaction())
				{
					try
					{
						using (SqlCommand checkCopyCmd = new SqlCommand(
							@"SELECT COUNT(1) FROM dbo.Resources r
							  INNER JOIN dbo.PhysicalCopies pc ON r.ResourceId = pc.ResourceId
							  WHERE r.ResourceId = @ResourceId AND r.ResourceType = N'Fiziksel' AND pc.IsLoanable = 1",
							connection, transaction))
						{
							checkCopyCmd.Parameters.Add(Param("@ResourceId", resourceId));
							if (Convert.ToInt32(checkCopyCmd.ExecuteScalar()) == 0)
								throw new InvalidOperationException("Yalnızca ödünç verilebilir fiziksel kaynaklar için rezervasyon yapılabilir.");
						}

						using (SqlCommand checkLoanCmd = new SqlCommand(
							@"SELECT COUNT(1) FROM dbo.Loans l
							  INNER JOIN dbo.PhysicalCopies pc ON l.CopyId = pc.CopyId
							  WHERE pc.ResourceId = @ResourceId AND l.UserId = @UserId AND l.ReturnDate IS NULL",
							connection, transaction))
						{
							checkLoanCmd.Parameters.Add(Param("@ResourceId", resourceId));
							checkLoanCmd.Parameters.Add(Param("@UserId", userId));
							if (Convert.ToInt32(checkLoanCmd.ExecuteScalar()) > 0)
								throw new InvalidOperationException("Bu kaynak şu anda üzerinizde ödünç olarak görünmektedir.");
						}

						using (SqlCommand checkResCmd = new SqlCommand(
							@"SELECT COUNT(1) FROM dbo.Reservations
							  WHERE ResourceId = @ResourceId AND UserId = @UserId AND Status IN (N'Beklemede', N'Hazir')",
							connection, transaction))
						{
							checkResCmd.Parameters.Add(Param("@ResourceId", resourceId));
							checkResCmd.Parameters.Add(Param("@UserId", userId));
							if (Convert.ToInt32(checkResCmd.ExecuteScalar()) > 0)
								throw new InvalidOperationException("Bu kaynak için zaten aktif bir rezervasyonunuz bulunmaktadır.");
						}

						using (SqlCommand insertCmd = new SqlCommand(
							@"INSERT INTO dbo.Reservations (ResourceId, UserId, Status)
							  VALUES (@ResourceId, @UserId, N'Beklemede')",
							connection, transaction))
						{
							insertCmd.Parameters.Add(Param("@ResourceId", resourceId));
							insertCmd.Parameters.Add(Param("@UserId", userId));
							insertCmd.ExecuteNonQuery();
						}

						transaction.Commit();
					}
					catch
					{
						transaction.Rollback();
						throw;
					}
				}
			}
		}

		/// <summary>Cancels an active reservation and releases or reassigns any copy held for it.</summary>
		public static void CancelReservation(int reservationId, int userId)
		{
			using (SqlConnection connection = GetConnection())
			{
				connection.Open();
				using (SqlTransaction transaction = connection.BeginTransaction())
				{
					try
					{
						int resourceId;
						object assignedCopyObj = null;
						string status;

						using (SqlCommand selectCmd = new SqlCommand(
							@"SELECT ResourceId, AssignedCopyId, Status
							  FROM dbo.Reservations WITH (UPDLOCK, HOLDLOCK)
							  WHERE ReservationId = @ReservationId AND UserId = @UserId",
							connection, transaction))
						{
							selectCmd.Parameters.Add(Param("@ReservationId", reservationId));
							selectCmd.Parameters.Add(Param("@UserId", userId));
							using (SqlDataReader reader = selectCmd.ExecuteReader())
							{
								if (!reader.Read())
									throw new InvalidOperationException("İptal edilecek rezervasyon kaydı bulunamadı.");

								resourceId = Convert.ToInt32(reader["ResourceId"]);
								assignedCopyObj = reader["AssignedCopyId"];
								status = Convert.ToString(reader["Status"]);
							}
						}

						if (status != "Beklemede" && status != "Hazir")
							throw new InvalidOperationException("Yalnızca beklemedeki veya hazır rezervasyonlar iptal edilebilir.");

						using (SqlCommand cancelCmd = new SqlCommand(
							"UPDATE dbo.Reservations SET Status = N'Iptal' WHERE ReservationId = @ReservationId",
							connection, transaction))
						{
							cancelCmd.Parameters.Add(Param("@ReservationId", reservationId));
							cancelCmd.ExecuteNonQuery();
						}

						if (status == "Hazir" && assignedCopyObj != null && assignedCopyObj != DBNull.Value)
						{
							int copyId = Convert.ToInt32(assignedCopyObj);
							int? nextResId = null;
							int nextUserId = 0;
							string nextEmail = null;

							using (SqlCommand nextCmd = new SqlCommand(
								@"SELECT TOP 1 r.ReservationId, r.UserId, u.Email
								  FROM dbo.Reservations r
								  INNER JOIN dbo.Users u ON r.UserId = u.UserId
								  WHERE r.ResourceId = @ResourceId AND r.Status = N'Beklemede'
								  ORDER BY r.ReservedAt ASC",
								connection, transaction))
							{
								nextCmd.Parameters.Add(Param("@ResourceId", resourceId));
								using (SqlDataReader reader = nextCmd.ExecuteReader())
								{
									if (reader.Read())
									{
										nextResId = Convert.ToInt32(reader["ReservationId"]);
										nextUserId = Convert.ToInt32(reader["UserId"]);
										nextEmail = Convert.ToString(reader["Email"]);
									}
								}
							}

							if (nextResId.HasValue)
							{
								using (SqlCommand promoteCmd = new SqlCommand(
									@"UPDATE dbo.Reservations
									  SET Status = N'Hazir', AssignedCopyId = @CopyId, ReadyUntil = DATEADD(DAY, 2, SYSDATETIME())
									  WHERE ReservationId = @NextResId",
									connection, transaction))
								{
									promoteCmd.Parameters.Add(Param("@CopyId", copyId));
									promoteCmd.Parameters.Add(Param("@NextResId", nextResId.Value));
									promoteCmd.ExecuteNonQuery();
								}

								using (SqlCommand mailCmd = new SqlCommand(
									@"INSERT INTO dbo.MailQueue (UserId, ToEmail, MailType, Subject, Body)
									  SELECT @UserId, @ToEmail, N'Rezervasyon', N'Rezerve Ettiginiz Kaynak Hazir',
											 N'""' + Title + N'"" kaynagi bankoda ayrilmistir. 2 gun icinde teslim alabilirsiniz.'
									  FROM dbo.Resources WHERE ResourceId = @ResourceId",
									connection, transaction))
								{
									mailCmd.Parameters.Add(Param("@UserId", nextUserId));
									mailCmd.Parameters.Add(Param("@ToEmail", nextEmail));
									mailCmd.Parameters.Add(Param("@ResourceId", resourceId));
									mailCmd.ExecuteNonQuery();
								}
							}
							else
							{
								using (SqlCommand shelfCmd = new SqlCommand(
									"UPDATE dbo.PhysicalCopies SET Status = N'Rafta' WHERE CopyId = @CopyId",
									connection, transaction))
								{
									shelfCmd.Parameters.Add(Param("@CopyId", copyId));
									shelfCmd.ExecuteNonQuery();
								}
							}
						}

						transaction.Commit();
					}
					catch
					{
						transaction.Rollback();
						throw;
					}
				}
			}
		}

		#endregion

		#region Reading lists / requests

		public static DataTable GetReadingListsByUser(int userId)
		{
			const string sql = @"SELECT ul.ReadingListId, ul.ListName, ul.CreatedAt, COUNT(rli.ReadingListItemId) AS ItemCount
								 FROM dbo.UserReadingLists ul
								 LEFT JOIN dbo.ReadingListItems rli ON ul.ReadingListId = rli.ReadingListId
								 WHERE ul.UserId = @UserId
								 GROUP BY ul.ReadingListId, ul.ListName, ul.CreatedAt
								 ORDER BY ul.CreatedAt DESC";
			return ExecuteQuery(sql, Param("@UserId", userId));
		}

		public static int CreateReadingList(int userId, string listName)
		{
			string trimmed = (listName ?? string.Empty).Trim();
			if (string.IsNullOrEmpty(trimmed))
				throw new InvalidOperationException("Okuma listesi adı boş olamaz.");

			object result = ExecuteScalar(
				"INSERT INTO dbo.UserReadingLists (UserId, ListName) VALUES (@UserId, @ListName); SELECT SCOPE_IDENTITY();",
				Param("@UserId", userId),
				Param("@ListName", trimmed));
			return Convert.ToInt32(result);
		}

		public static void DeleteReadingList(int readingListId, int userId)
		{
			ExecuteNonQuery("DELETE FROM dbo.UserReadingLists WHERE ReadingListId = @ReadingListId AND UserId = @UserId",
				Param("@ReadingListId", readingListId),
				Param("@UserId", userId));
		}

		public static DataTable GetReadingListItems(int readingListId)
		{
			const string sql = @"SELECT rli.ReadingListItemId, rli.ReadingListId, rli.ResourceId,
										r.Title, r.Author, r.Publisher, r.PublicationYear, r.ResourceType, c.CategoryName, rli.AddedAt
								 FROM dbo.ReadingListItems rli
								 INNER JOIN dbo.Resources r ON rli.ResourceId = r.ResourceId
								 INNER JOIN dbo.Categories c ON r.CategoryId = c.CategoryId
								 WHERE rli.ReadingListId = @ReadingListId
								 ORDER BY rli.AddedAt DESC";
			return ExecuteQuery(sql, Param("@ReadingListId", readingListId));
		}

		public static void AddReadingListItem(int readingListId, int resourceId)
		{
			object exists = ExecuteScalar(
				"SELECT COUNT(1) FROM dbo.ReadingListItems WHERE ReadingListId = @ReadingListId AND ResourceId = @ResourceId",
				Param("@ReadingListId", readingListId),
				Param("@ResourceId", resourceId));

			if (Convert.ToInt32(exists) > 0)
				throw new InvalidOperationException("Bu kaynak seçili okuma listesinde zaten mevcut.");

			ExecuteNonQuery(
				"INSERT INTO dbo.ReadingListItems (ReadingListId, ResourceId) VALUES (@ReadingListId, @ResourceId)",
				Param("@ReadingListId", readingListId),
				Param("@ResourceId", resourceId));
		}

		public static void RemoveReadingListItem(int readingListItemId, int userId)
		{
			const string sql = @"DELETE rli FROM dbo.ReadingListItems rli
								 INNER JOIN dbo.UserReadingLists ul ON rli.ReadingListId = ul.ReadingListId
								 WHERE rli.ReadingListItemId = @ReadingListItemId AND ul.UserId = @UserId";
			ExecuteNonQuery(sql,
				Param("@ReadingListItemId", readingListItemId),
				Param("@UserId", userId));
		}

		public static DataTable GetResourceRequestsByUser(int userId)
		{
			const string sql = @"SELECT RequestId, Title, Author, Publisher, ISBN_ISSN, SuggestedType, Justification, Status, CreatedAt
								 FROM dbo.ResourceRequests
								 WHERE RequestedByUserId = @RequestedByUserId
								 ORDER BY CreatedAt DESC";
			return ExecuteQuery(sql, Param("@RequestedByUserId", userId));
		}

		public static void CreateResourceRequest(int userId, string title, string author, string publisher, string isbnIssn, string suggestedType, string justification)
		{
			string trimmedTitle = (title ?? string.Empty).Trim();
			string trimmedAuthor = (author ?? string.Empty).Trim();
			string trimmedPublisher = (publisher ?? string.Empty).Trim();
			string trimmedIsbn = (isbnIssn ?? string.Empty).Trim();
			string trimmedJustification = (justification ?? string.Empty).Trim();
			string trimmedType = (suggestedType ?? string.Empty).Trim();

			if (string.IsNullOrEmpty(trimmedTitle))
				throw new InvalidOperationException("Talep edilen kaynak adı boş olamaz.");
			if (string.IsNullOrEmpty(trimmedAuthor))
				throw new InvalidOperationException("Yazar bilgisi boş olamaz.");
			if (string.IsNullOrEmpty(trimmedPublisher))
				throw new InvalidOperationException("Yayınevi bilgisi boş olamaz.");
			if (string.IsNullOrEmpty(trimmedIsbn))
				throw new InvalidOperationException("ISBN / ISSN bilgisi boş olamaz.");
			if (string.IsNullOrEmpty(trimmedType))
				throw new InvalidOperationException("Önerilen kaynak türü seçilmelidir.");
			if (string.IsNullOrEmpty(trimmedJustification))
				throw new InvalidOperationException("Talep gerekçesi / açıklama boş olamaz.");

			const string sql = @"INSERT INTO dbo.ResourceRequests
								 (RequestedByUserId, Title, Author, Publisher, ISBN_ISSN, SuggestedType, Justification)
								 VALUES (@RequestedByUserId, @Title, @Author, @Publisher, @ISBN_ISSN, @SuggestedType, @Justification)";

			ExecuteNonQuery(sql,
				Param("@RequestedByUserId", userId),
				Param("@Title", trimmedTitle),
				Param("@Author", trimmedAuthor),
				Param("@Publisher", trimmedPublisher),
				Param("@ISBN_ISSN", trimmedIsbn),
				Param("@SuggestedType", trimmedType),
				Param("@Justification", trimmedJustification));
		}

		/// <summary>Deletes a member's own resource request only while its status is Beklemede.</summary>
		public static void DeleteResourceRequest(int requestId, int userId)
		{
			using (SqlConnection connection = GetConnection())
			{
				connection.Open();
				using (SqlTransaction transaction = connection.BeginTransaction())
				{
					try
					{
						object statusObj;
						using (SqlCommand selectCmd = new SqlCommand(
							@"SELECT Status
							  FROM dbo.ResourceRequests WITH (UPDLOCK, HOLDLOCK)
							  WHERE RequestId = @RequestId AND RequestedByUserId = @UserId",
							connection, transaction))
						{
							selectCmd.Parameters.Add(Param("@RequestId", requestId));
							selectCmd.Parameters.Add(Param("@UserId", userId));
							statusObj = selectCmd.ExecuteScalar();
						}

						if (statusObj == null || statusObj == DBNull.Value)
							throw new InvalidOperationException("Silinecek kaynak talebi bulunamadı.");

						if (Convert.ToString(statusObj) != "Beklemede")
							throw new InvalidOperationException("Yalnızca 'Beklemede' durumundaki kaynak talepleri silinebilir.");

						using (SqlCommand deleteCmd = new SqlCommand(
							@"DELETE FROM dbo.ResourceRequests
							  WHERE RequestId = @RequestId AND RequestedByUserId = @UserId",
							connection, transaction))
						{
							deleteCmd.Parameters.Add(Param("@RequestId", requestId));
							deleteCmd.Parameters.Add(Param("@UserId", userId));
							deleteCmd.ExecuteNonQuery();
						}

						transaction.Commit();
					}
					catch
					{
						transaction.Rollback();
						throw;
					}
				}
			}
		}

		#endregion

		#region Lookups / maintenance

		/// <summary>Returns active email domains that allow self-registration (e.g. @isik.edu.tr -&gt; Ogrenci).</summary>
		public static DataTable GetAllowedSelfRegistrationDomains()
		{
			const string sql = @"SELECT d.DomainName, r.RoleName
								 FROM dbo.EmailDomainRules d
								 INNER JOIN dbo.Roles r ON d.DefaultRoleId = r.RoleId
								 WHERE d.IsActive = 1 AND d.IsSelfRegistrationAllowed = 1
								 ORDER BY d.DomainRuleId";
			return ExecuteQuery(sql);
		}

		/// <summary>
		/// Creates a timed reset code via sp_RequestPasswordReset and queues an email record in dbo.MailQueue.
		/// </summary>
		public static void RequestPasswordResetAndQueueMail(string email, string code, int validMinutes = 5)
		{
			RequestPasswordReset(email, code, validMinutes);

			const string queueSql = @"INSERT INTO dbo.MailQueue (UserId, ToEmail, MailType, Subject, Body)
									  SELECT UserId, Email, N'SifreSifirlama',
											 N'Kütüphane Şifre Sıfırlama Kodu',
											 N'Doğrulama kodunuz: ' + @Code + N' (Geçerlilik: ' + CAST(@ValidMinutes AS NVARCHAR(10)) + N' dakika)'
									  FROM dbo.Users
									  WHERE Email = @Email AND IsActive = 1";

			ExecuteNonQuery(queueSql,
				Param("@Email", NormalizeEmail(email)),
				Param("@Code", code),
				Param("@ValidMinutes", validMinutes));
		}

		public static DataTable GetRoles()
		{
			return ExecuteQuery("SELECT RoleId, RoleName, Description FROM dbo.Roles ORDER BY RoleId");
		}

		public static DataTable GetMemberRules()
		{
			return ExecuteQuery("SELECT * FROM dbo.MemberRules ORDER BY MemberRuleId");
		}

		/// <summary>Queues due-date reminders and overdue fine e-mails.</summary>
		public static void ProcessNotificationsAndLostItems()
		{
			ExecuteStoredProcedureNonQuery("dbo.sp_ProcessNotificationsAndLostItems");
		}

		#endregion

		#region Search helpers

		private static readonly char[] SearchWordSeparators =
		{
			' ', '\t', '\r', '\n', '-', '_', '.', ',', ':', ';', '/', '\\', '(', ')', '[', ']', '\'', '"'
		};

		private sealed class RankedSearchRow
		{
			public int Score { get; set; }
			public int Index { get; set; }
			public DataRow Row { get; set; }
		}

		/// <summary>
		/// Filters and ranks rows using Turkish character folding (ç->c, ğ->g, ı/İ->i, ö->o, ş->s, ü->u)
		/// plus Damerau-Levenshtein typo tolerance across words and prefixes.
		/// </summary>
		internal static DataTable FilterByFuzzySearch(DataTable source, string keyword, params string[] columns)
		{
			if (source == null || columns == null || columns.Length == 0)
				return source;

			string foldedQuery = NormalizeSearchText(keyword);
			if (string.IsNullOrEmpty(foldedQuery))
				return source;

			string[] queryTokens = foldedQuery.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			if (queryTokens.Length == 0)
				return source;

			List<RankedSearchRow> matches = new List<RankedSearchRow>();
			for (int i = 0; i < source.Rows.Count; i++)
			{
				DataRow row = source.Rows[i];
				int score = ScoreRowMatch(row, foldedQuery, queryTokens, columns);
				if (score >= 0)
					matches.Add(new RankedSearchRow { Score = score, Index = i, Row = row });
			}

			matches.Sort((a, b) =>
			{
				int cmp = a.Score.CompareTo(b.Score);
				return cmp != 0 ? cmp : a.Index.CompareTo(b.Index);
			});

			DataTable filtered = source.Clone();
			foreach (RankedSearchRow item in matches)
				filtered.ImportRow(item.Row);

			return filtered;
		}

		internal static string NormalizeSearchText(string input)
		{
			if (string.IsNullOrWhiteSpace(input))
				return string.Empty;

			string decomposed = input.Normalize(NormalizationForm.FormD);
			StringBuilder builder = new StringBuilder(decomposed.Length);
			bool prevSpace = true;

			foreach (char c in decomposed)
			{
				if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
					continue;

				char folded;
				switch (c)
				{
					case 'Ç': case 'ç': folded = 'c'; break;
					case 'Ğ': case 'ğ': folded = 'g'; break;
					case 'İ': case 'I': case 'ı': case 'i': folded = 'i'; break;
					case 'Ö': case 'ö': folded = 'o'; break;
					case 'Ş': case 'ş': folded = 's'; break;
					case 'Ü': case 'ü': folded = 'u'; break;
					default: folded = char.ToLowerInvariant(c); break;
				}

				if (char.IsWhiteSpace(folded))
				{
					if (!prevSpace)
					{
						builder.Append(' ');
						prevSpace = true;
					}
				}
				else
				{
					builder.Append(folded);
					prevSpace = false;
				}
			}

			int len = builder.Length;
			if (len > 0 && builder[len - 1] == ' ')
				builder.Length = len - 1;

			return builder.ToString();
		}

		private sealed class SearchFieldEntry
		{
			public int ColumnIndex { get; set; }
			public string Text { get; set; }
			public string[] Words { get; set; }
		}

		private static int ScoreRowMatch(DataRow row, string foldedQuery, string[] queryTokens, string[] columns)
		{
			List<SearchFieldEntry> fields = new List<SearchFieldEntry>(columns.Length);

			for (int colIndex = 0; colIndex < columns.Length; colIndex++)
			{
				string col = columns[colIndex];
				if (!row.Table.Columns.Contains(col) || row[col] == DBNull.Value)
					continue;

				string normalized = NormalizeSearchText(Convert.ToString(row[col]));
				if (string.IsNullOrEmpty(normalized))
					continue;

				string[] words = normalized.Split(SearchWordSeparators, StringSplitOptions.RemoveEmptyEntries);
				if (normalized == foldedQuery)
					return colIndex;

				if (normalized.IndexOf(foldedQuery, StringComparison.Ordinal) >= 0)
					return 10 + colIndex;

				fields.Add(new SearchFieldEntry
				{
					ColumnIndex = colIndex,
					Text = normalized,
					Words = words
				});
			}

			if (fields.Count == 0)
				return -1;

			int totalScore = 100;
			foreach (string token in queryTokens)
			{
				int bestTokenScore = ScoreTokenAgainstFields(token, fields);
				if (bestTokenScore < 0)
					return -1;
				totalScore += bestTokenScore;
			}

			return totalScore;
		}

		private static int ScoreTokenAgainstFields(string token, List<SearchFieldEntry> fields)
		{
			int best = int.MaxValue;
			int maxEdits = token.Length <= 2 ? 0 : (token.Length <= 5 ? 1 : 2);

			foreach (SearchFieldEntry field in fields)
			{
				foreach (string word in field.Words)
				{
					if (word == token)
					{
						int exactScore = field.ColumnIndex;
						if (exactScore < best)
							best = exactScore;
					}
				}

				if (field.Text.IndexOf(token, StringComparison.Ordinal) >= 0)
				{
					int subScore = 20 + field.ColumnIndex;
					if (subScore < best)
						best = subScore;
					continue;
				}

				if (maxEdits == 0)
					continue;

				foreach (string word in field.Words)
				{
					if (word.Length < 3 || word.Length < token.Length - maxEdits)
						continue;

					if (Math.Abs(word.Length - token.Length) <= maxEdits)
					{
						int d = ComputeDamerauLevenshtein(token, word, maxEdits);
						if (d <= maxEdits)
						{
							int fuzzyScore = (d * 100) + field.ColumnIndex;
							if (fuzzyScore < best)
								best = fuzzyScore;
						}
					}

					// Check prefix slices only for 4+ char queries matching longer Turkish suffixed words (e.g. "algritma" -> "algoritmalara")
					if (token.Length >= 4 && word.Length > token.Length)
					{
						int maxSlice = Math.Min(word.Length, token.Length + maxEdits);
						for (int sliceLen = Math.Max(4, token.Length - 1); sliceLen <= maxSlice; sliceLen++)
						{
							int d = ComputeDamerauLevenshtein(token, word.Substring(0, sliceLen), maxEdits);
							if (d <= maxEdits)
							{
								int sliceScore = (d * 100) + 30 + field.ColumnIndex;
								if (sliceScore < best)
									best = sliceScore;
							}
						}
					}
				}
			}

			return best < int.MaxValue ? best : -1;
		}

		private static int ComputeDamerauLevenshtein(string a, string b, int maxDistance)
		{
			int n = a.Length;
			int m = b.Length;
			if (Math.Abs(n - m) > maxDistance)
				return maxDistance + 1;

			int[,] d = new int[n + 1, m + 1];
			for (int i = 0; i <= n; i++) d[i, 0] = i;
			for (int j = 0; j <= m; j++) d[0, j] = j;

			for (int i = 1; i <= n; i++)
			{
				int rowMin = int.MaxValue;
				for (int j = 1; j <= m; j++)
				{
					int cost = a[i - 1] == b[j - 1] ? 0 : 1;
					int min = Math.Min(
						Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
						d[i - 1, j - 1] + cost);

					if (i > 1 && j > 1 && a[i - 1] == b[j - 2] && a[i - 2] == b[j - 1])
						min = Math.Min(min, d[i - 2, j - 2] + 1);

					d[i, j] = min;
					if (min < rowMin)
						rowMin = min;
				}

				if (rowMin > maxDistance)
					return maxDistance + 1;
			}

			return d[n, m];
		}

		#endregion

		#region Errors

		/// <summary>Turns an exception into a message that can be shown to the user.</summary>
		public static string GetErrorMessage(Exception ex)
		{
			SqlException sqlEx = ex as SqlException;
			if (sqlEx != null)
			{
				// Business rule errors raised by the stored procedures (THROW 50001, ...)
				if (sqlEx.Number >= 50000)
					return sqlEx.Message;

				if (Array.IndexOf(ConnectionErrorNumbers, sqlEx.Number) >= 0)
					return "Veritabanına bağlanılamadı. SQL Server'ın çalıştığından ve App.config içindeki bağlantı ayarlarının doğru olduğundan emin olun.";

				if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
					return "Bu benzersiz kayıt değeri (ör. e-posta, barkod, arşiv kodu veya ad) sistemde zaten mevcut.";

				if (sqlEx.Number == 547)
					return "Bu kayıt başka kayıtlarla (ödünç, rezervasyon, kopya veya kural) ilişkili olduğu için işlem gerçekleştirilemedi.";

				return "Veritabanı hatası: " + sqlEx.Message;
			}

			return ex.Message;
		}

		#endregion
	}
}
