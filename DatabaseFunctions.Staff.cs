using System;
using System.Data;
using System.Data.SqlClient;

namespace LibraryOtomation
{
	internal static partial class DatabaseFunctions
	{
		#region Desk / Circulation (Referans)

		public static DataTable GetMembersLookup(string keyword)
		{
			const string sql = @"SELECT u.UserId, u.FullName, u.Email, u.StudentOrStaffNo, r.RoleName, mr.RuleName
								 FROM dbo.Users u
								 INNER JOIN dbo.Roles r ON u.RoleId = r.RoleId
								 INNER JOIN dbo.MemberRules mr ON u.MemberRuleId = mr.MemberRuleId
								 WHERE u.IsActive = 1
								 ORDER BY u.FullName";

			return FilterByFuzzySearch(ExecuteQuery(sql), keyword, "FullName", "Email", "StudentOrStaffNo", "RoleName", "RuleName");
		}

		public static DataTable GetLoanableCopies(string keyword)
		{
			const string sql = @"SELECT pc.CopyId, pc.Barcode, r.Title, pc.MaterialKind, pc.ShelfCode, pc.Status
								 FROM dbo.PhysicalCopies pc
								 INNER JOIN dbo.Resources r ON pc.ResourceId = r.ResourceId
								 WHERE pc.IsLoanable = 1
								   AND pc.Status IN (N'Rafta', N'Rezerve')
								 ORDER BY r.Title, pc.Barcode";

			return FilterByFuzzySearch(ExecuteQuery(sql), keyword, "Barcode", "Title", "ShelfCode", "MaterialKind");
		}

		public static void RecallLoan(int loanId)
		{
			using (SqlConnection connection = GetConnection())
			{
				connection.Open();
				using (SqlTransaction tx = connection.BeginTransaction())
				{
					try
					{
						int affected;
						using (SqlCommand updateCmd = new SqlCommand(
							@"UPDATE dbo.Loans
							  SET IsRecalled = 1, RecalledAt = ISNULL(RecalledAt, SYSDATETIME())
							  WHERE LoanId = @LoanId AND ReturnDate IS NULL",
							connection, tx))
						{
							updateCmd.Parameters.Add(Param("@LoanId", loanId));
							affected = updateCmd.ExecuteNonQuery();
						}

						if (affected == 0)
							throw new InvalidOperationException("Geri çağrılacak aktif ödünç kaydı bulunamadı.");

						using (SqlCommand mailCmd = new SqlCommand(
							@"INSERT INTO dbo.MailQueue (UserId, ToEmail, MailType, Subject, Body)
							  SELECT l.UserId, u.Email, N'Hatirlatma',
									 N'Kütüphane Kaynak Geri Çağırma Bildirimi',
									 N'""' + r.Title + N'"" yayını geri çağrılmıştır. Lütfen en kısa sürede bankoya iade ediniz.'
							  FROM dbo.Loans l
							  INNER JOIN dbo.Users u ON l.UserId = u.UserId
							  INNER JOIN dbo.PhysicalCopies pc ON l.CopyId = pc.CopyId
							  INNER JOIN dbo.Resources r ON pc.ResourceId = r.ResourceId
							  WHERE l.LoanId = @LoanId",
							connection, tx))
						{
							mailCmd.Parameters.Add(Param("@LoanId", loanId));
							mailCmd.ExecuteNonQuery();
						}

						tx.Commit();
					}
					catch
					{
						tx.Rollback();
						throw;
					}
				}
			}
		}

		public static DataTable GetAllFines(bool unpaidOnly)
		{
			const string sql = @"SELECT f.FineId, f.LoanId, f.UserId, u.FullName, u.Email,
										r.Title, f.FineType, f.LateDays, f.Amount, f.IsPaid, f.PaidAt, f.CreatedAt
								 FROM dbo.Fines f
								 INNER JOIN dbo.Users u ON f.UserId = u.UserId
								 LEFT JOIN dbo.Loans l ON f.LoanId = l.LoanId
								 LEFT JOIN dbo.PhysicalCopies pc ON l.CopyId = pc.CopyId
								 LEFT JOIN dbo.Resources r ON pc.ResourceId = r.ResourceId
								 WHERE (@UnpaidOnly = 0 OR f.IsPaid = 0)
								 ORDER BY f.IsPaid ASC, f.CreatedAt DESC";

			return ExecuteQuery(sql, Param("@UnpaidOnly", unpaidOnly));
		}

		public static void MarkFinePaid(int fineId)
		{
			int affected = ExecuteNonQuery(
				"UPDATE dbo.Fines SET IsPaid = 1, PaidAt = SYSDATETIME() WHERE FineId = @FineId AND IsPaid = 0",
				Param("@FineId", fineId));

			if (affected == 0)
				throw new InvalidOperationException("Ödenecek aktif ceza kaydı bulunamadı veya zaten ödenmiş.");
		}

		public static DataTable GetAllReservations(string statusFilter)
		{
			const string sql = @"SELECT rv.ReservationId, rv.ResourceId, r.Title, rv.UserId, u.FullName, u.Email,
										rv.AssignedCopyId, pc.Barcode AS AssignedBarcode,
										rv.ReservedAt, rv.ReadyUntil, rv.Status
								 FROM dbo.Reservations rv
								 INNER JOIN dbo.Resources r ON rv.ResourceId = r.ResourceId
								 INNER JOIN dbo.Users u ON rv.UserId = u.UserId
								 LEFT JOIN dbo.PhysicalCopies pc ON rv.AssignedCopyId = pc.CopyId
								 WHERE (@Status IS NULL OR rv.Status = @Status)
								 ORDER BY rv.ReservedAt DESC";

			SqlParameter statusParam = new SqlParameter("@Status", SqlDbType.NVarChar, 20);
			statusParam.Value = string.IsNullOrWhiteSpace(statusFilter) ? (object)DBNull.Value : statusFilter.Trim();

			return ExecuteQuery(sql, statusParam);
		}

		public static int ExpireOverdueReadyReservations()
		{
			using (SqlConnection connection = GetConnection())
			{
				connection.Open();
				using (SqlTransaction tx = connection.BeginTransaction())
				{
					try
					{
						DataTable expired = new DataTable();
						using (SqlCommand selectCmd = new SqlCommand(
							@"SELECT ReservationId, ResourceId, AssignedCopyId
							  FROM dbo.Reservations WITH (UPDLOCK, HOLDLOCK)
							  WHERE Status = N'Hazir' AND ReadyUntil IS NOT NULL AND ReadyUntil < SYSDATETIME()",
							connection, tx))
						using (SqlDataAdapter adapter = new SqlDataAdapter(selectCmd))
						{
							adapter.Fill(expired);
						}

						foreach (DataRow row in expired.Rows)
						{
							int resId = Convert.ToInt32(row["ReservationId"]);
							int resourceId = Convert.ToInt32(row["ResourceId"]);

							using (SqlCommand expireCmd = new SqlCommand(
								"UPDATE dbo.Reservations SET Status = N'SuresiDoldu' WHERE ReservationId = @ResId",
								connection, tx))
							{
								expireCmd.Parameters.Add(Param("@ResId", resId));
								expireCmd.ExecuteNonQuery();
							}

							if (row["AssignedCopyId"] == DBNull.Value)
								continue;

							int copyId = Convert.ToInt32(row["AssignedCopyId"]);
							int? nextResId = null;
							int nextUserId = 0;
							string nextEmail = null;

							using (SqlCommand nextCmd = new SqlCommand(
								@"SELECT TOP 1 r.ReservationId, r.UserId, u.Email
								  FROM dbo.Reservations r
								  INNER JOIN dbo.Users u ON r.UserId = u.UserId
								  WHERE r.ResourceId = @ResourceId AND r.Status = N'Beklemede'
								  ORDER BY r.ReservedAt ASC",
								connection, tx))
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
									connection, tx))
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
									connection, tx))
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
									connection, tx))
								{
									shelfCmd.Parameters.Add(Param("@CopyId", copyId));
									shelfCmd.ExecuteNonQuery();
								}
							}
						}

						tx.Commit();
						return expired.Rows.Count;
					}
					catch
					{
						tx.Rollback();
						throw;
					}
				}
			}
		}

		public static string PreparePendingReservation(int reservationId)
		{
			using (SqlConnection connection = GetConnection())
			{
				connection.Open();
				using (SqlTransaction tx = connection.BeginTransaction())
				{
					try
					{
						int resourceId = 0;
						int userId = 0;
						string status = null;
						string email = null;
						string title = null;

						using (SqlCommand resCmd = new SqlCommand(
							@"SELECT rv.ResourceId, rv.UserId, rv.Status, u.Email, r.Title
							  FROM dbo.Reservations rv WITH (UPDLOCK, HOLDLOCK)
							  INNER JOIN dbo.Users u ON rv.UserId = u.UserId
							  INNER JOIN dbo.Resources r ON rv.ResourceId = r.ResourceId
							  WHERE rv.ReservationId = @ReservationId",
							connection, tx))
						{
							resCmd.Parameters.Add(Param("@ReservationId", reservationId));
							using (SqlDataReader reader = resCmd.ExecuteReader())
							{
								if (!reader.Read())
									throw new InvalidOperationException("Rezervasyon kaydı bulunamadı.");

								resourceId = Convert.ToInt32(reader["ResourceId"]);
								userId = Convert.ToInt32(reader["UserId"]);
								status = Convert.ToString(reader["Status"]);
								email = Convert.ToString(reader["Email"]);
								title = Convert.ToString(reader["Title"]);
							}
						}

						if (!string.Equals(status, "Beklemede", StringComparison.OrdinalIgnoreCase))
							throw new InvalidOperationException("Yalnızca 'Beklemede' durumundaki rezervasyonlar onaylanabilir.");

						int copyId = 0;
						string barcode = null;

						using (SqlCommand copyCmd = new SqlCommand(
							@"SELECT TOP 1 CopyId, Barcode
							  FROM dbo.PhysicalCopies WITH (UPDLOCK, HOLDLOCK)
							  WHERE ResourceId = @ResourceId AND IsLoanable = 1 AND Status = N'Rafta'
							  ORDER BY CopyId ASC",
							connection, tx))
						{
							copyCmd.Parameters.Add(Param("@ResourceId", resourceId));
							using (SqlDataReader reader = copyCmd.ExecuteReader())
							{
								if (reader.Read())
								{
									copyId = Convert.ToInt32(reader["CopyId"]);
									barcode = Convert.ToString(reader["Barcode"]);
								}
							}
						}

						if (copyId == 0)
							throw new InvalidOperationException("Bu kaynağın rafta ödünç verilebilir boş kopyası bulunmuyor. İade alındığında rezervasyon sıradaki üyeye otomatik atanacaktır.");

						using (SqlCommand updateResCmd = new SqlCommand(
							@"UPDATE dbo.Reservations
							  SET Status = N'Hazir', AssignedCopyId = @CopyId, ReadyUntil = DATEADD(DAY, 2, SYSDATETIME())
							  WHERE ReservationId = @ReservationId",
							connection, tx))
						{
							updateResCmd.Parameters.Add(Param("@CopyId", copyId));
							updateResCmd.Parameters.Add(Param("@ReservationId", reservationId));
							updateResCmd.ExecuteNonQuery();
						}

						using (SqlCommand updateCopyCmd = new SqlCommand(
							"UPDATE dbo.PhysicalCopies SET Status = N'Rezerve' WHERE CopyId = @CopyId",
							connection, tx))
						{
							updateCopyCmd.Parameters.Add(Param("@CopyId", copyId));
							updateCopyCmd.ExecuteNonQuery();
						}

						using (SqlCommand mailCmd = new SqlCommand(
							@"INSERT INTO dbo.MailQueue (UserId, ToEmail, MailType, Subject, Body)
							  VALUES (@UserId, @ToEmail, N'Rezervasyon', @Subject, @Body)",
							connection, tx))
						{
							mailCmd.Parameters.Add(Param("@UserId", userId));
							mailCmd.Parameters.Add(Param("@ToEmail", email));
							mailCmd.Parameters.Add(Param("@Subject", "Rezerve Ettiğiniz Kaynak Hazır"));
							mailCmd.Parameters.Add(Param("@Body", "\"" + title + "\" kaynağı bankoda ayrılmıştır (Barkod: " + barcode + "). 2 gün içinde teslim alabilirsiniz."));
							mailCmd.ExecuteNonQuery();
						}

						tx.Commit();
						return barcode;
					}
					catch
					{
						tx.Rollback();
						throw;
					}
				}
			}
		}

		public static DataTable GetDamageReports(bool unresolvedOnly)
		{
			const string sql = @"SELECT d.DamageReportId, d.CopyId, pc.Barcode, r.Title, pc.Status AS CopyStatus,
										d.LoanId, u.FullName AS ReportedBy, d.DamageDescription, d.Severity,
										d.ReportedAt, d.IsResolved
								 FROM dbo.DamagedItemReports d
								 INNER JOIN dbo.PhysicalCopies pc ON d.CopyId = pc.CopyId
								 INNER JOIN dbo.Resources r ON pc.ResourceId = r.ResourceId
								 INNER JOIN dbo.Users u ON d.ReportedByUserId = u.UserId
								 WHERE (@UnresolvedOnly = 0 OR d.IsResolved = 0)
								 ORDER BY d.IsResolved ASC, d.ReportedAt DESC";

			return ExecuteQuery(sql, Param("@UnresolvedOnly", unresolvedOnly));
		}

		public static void ResolveDamageReport(int damageReportId, string newCopyStatus)
		{
			if (newCopyStatus != "Rafta" && newCopyStatus != "Onarimda" && newCopyStatus != "Kayip")
				throw new InvalidOperationException("Geçersiz kopya durumu seçildi.");

			using (SqlConnection connection = GetConnection())
			{
				connection.Open();
				using (SqlTransaction tx = connection.BeginTransaction())
				{
					try
					{
						object copyIdObj;
						using (SqlCommand getCmd = new SqlCommand(
							"SELECT CopyId FROM dbo.DamagedItemReports WHERE DamageReportId = @Id AND IsResolved = 0",
							connection, tx))
						{
							getCmd.Parameters.Add(Param("@Id", damageReportId));
							copyIdObj = getCmd.ExecuteScalar();
						}

						if (copyIdObj == null || copyIdObj == DBNull.Value)
							throw new InvalidOperationException("Çözümlenmemiş hasar kaydı bulunamadı.");

						using (SqlCommand resolveCmd = new SqlCommand(
							"UPDATE dbo.DamagedItemReports SET IsResolved = 1 WHERE DamageReportId = @Id",
							connection, tx))
						{
							resolveCmd.Parameters.Add(Param("@Id", damageReportId));
							resolveCmd.ExecuteNonQuery();
						}

						using (SqlCommand copyCmd = new SqlCommand(
							"UPDATE dbo.PhysicalCopies SET Status = @Status WHERE CopyId = @CopyId",
							connection, tx))
						{
							copyCmd.Parameters.Add(Param("@Status", newCopyStatus));
							copyCmd.Parameters.Add(Param("@CopyId", Convert.ToInt32(copyIdObj)));
							copyCmd.ExecuteNonQuery();
						}

						tx.Commit();
					}
					catch
					{
						tx.Rollback();
						throw;
					}
				}
			}
		}

		#endregion

		#region Physical Catalog & Categories (Katalogcu)

		public static DataTable GetPhysicalResources(string keyword)
		{
			const string sql = @"SELECT r.ResourceId, r.Title, r.Author, r.Publisher, r.PublicationYear,
										r.ISBN_ISSN, r.CategoryId, c.CategoryName, r.EstimatedPrice, r.Description,
										(SELECT COUNT(*) FROM dbo.PhysicalCopies pc WHERE pc.ResourceId = r.ResourceId) AS CopyCount
								 FROM dbo.Resources r
								 INNER JOIN dbo.Categories c ON r.CategoryId = c.CategoryId
								 WHERE r.ResourceType = N'Fiziksel'
								 ORDER BY r.Title";

			return FilterByFuzzySearch(ExecuteQuery(sql), keyword, "Title", "Author", "Publisher", "ISBN_ISSN", "CategoryName");
		}

		public static DataTable GetCopiesByResource(int resourceId)
		{
			const string sql = @"SELECT CopyId, ResourceId, Barcode, ShelfCode, MaterialKind, IsLoanable, Status, CreatedAt
								 FROM dbo.PhysicalCopies
								 WHERE ResourceId = @ResourceId
								 ORDER BY Barcode";
			return ExecuteQuery(sql, Param("@ResourceId", resourceId));
		}

		public static int CreatePhysicalResource(string title, string author, string publisher, int? publicationYear, string isbnIssn, int categoryId, decimal estimatedPrice, string description, int createdByUserId)
		{
			string trimmedTitle = (title ?? string.Empty).Trim();
			if (string.IsNullOrEmpty(trimmedTitle))
				throw new InvalidOperationException("Kaynak başlığı boş olamaz.");

			const string sql = @"INSERT INTO dbo.Resources
								 (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
								 VALUES (@Title, @Author, @Publisher, @PublicationYear, @ISBN_ISSN, @CategoryId, N'Fiziksel', @EstimatedPrice, @Description, @CreatedByUserId);
								 SELECT SCOPE_IDENTITY();";

			object result = ExecuteScalar(sql,
				Param("@Title", trimmedTitle),
				Param("@Author", string.IsNullOrWhiteSpace(author) ? null : author.Trim()),
				Param("@Publisher", string.IsNullOrWhiteSpace(publisher) ? null : publisher.Trim()),
				Param("@PublicationYear", publicationYear),
				Param("@ISBN_ISSN", string.IsNullOrWhiteSpace(isbnIssn) ? null : isbnIssn.Trim()),
				Param("@CategoryId", categoryId),
				Param("@EstimatedPrice", estimatedPrice),
				Param("@Description", string.IsNullOrWhiteSpace(description) ? null : description.Trim()),
				Param("@CreatedByUserId", createdByUserId));

			return Convert.ToInt32(result);
		}

		public static void UpdatePhysicalResource(int resourceId, string title, string author, string publisher, int? publicationYear, string isbnIssn, int categoryId, decimal estimatedPrice, string description)
		{
			string trimmedTitle = (title ?? string.Empty).Trim();
			if (string.IsNullOrEmpty(trimmedTitle))
				throw new InvalidOperationException("Kaynak başlığı boş olamaz.");

			const string sql = @"UPDATE dbo.Resources
								 SET Title = @Title, Author = @Author, Publisher = @Publisher,
									 PublicationYear = @PublicationYear, ISBN_ISSN = @ISBN_ISSN,
									 CategoryId = @CategoryId, EstimatedPrice = @EstimatedPrice,
									 Description = @Description, UpdatedAt = SYSDATETIME()
								 WHERE ResourceId = @ResourceId AND ResourceType = N'Fiziksel'";

			ExecuteNonQuery(sql,
				Param("@ResourceId", resourceId),
				Param("@Title", trimmedTitle),
				Param("@Author", string.IsNullOrWhiteSpace(author) ? null : author.Trim()),
				Param("@Publisher", string.IsNullOrWhiteSpace(publisher) ? null : publisher.Trim()),
				Param("@PublicationYear", publicationYear),
				Param("@ISBN_ISSN", string.IsNullOrWhiteSpace(isbnIssn) ? null : isbnIssn.Trim()),
				Param("@CategoryId", categoryId),
				Param("@EstimatedPrice", estimatedPrice),
				Param("@Description", string.IsNullOrWhiteSpace(description) ? null : description.Trim()));
		}

		public static void DeleteResource(int resourceId)
		{
			ExecuteNonQuery("DELETE FROM dbo.Resources WHERE ResourceId = @ResourceId", Param("@ResourceId", resourceId));
		}

		public static void CreatePhysicalCopy(int resourceId, string barcode, string shelfCode, string materialKind, bool isLoanable)
		{
			string trimmedBarcode = (barcode ?? string.Empty).Trim();
			string trimmedShelf = (shelfCode ?? string.Empty).Trim();
			if (string.IsNullOrEmpty(trimmedBarcode) || string.IsNullOrEmpty(trimmedShelf))
				throw new InvalidOperationException("Barkod ve raf kodu zorunludur.");

			const string sql = @"INSERT INTO dbo.PhysicalCopies (ResourceId, Barcode, ShelfCode, MaterialKind, IsLoanable, Status)
								 VALUES (@ResourceId, @Barcode, @ShelfCode, @MaterialKind, @IsLoanable, N'Rafta')";

			ExecuteNonQuery(sql,
				Param("@ResourceId", resourceId),
				Param("@Barcode", trimmedBarcode),
				Param("@ShelfCode", trimmedShelf),
				Param("@MaterialKind", materialKind),
				Param("@IsLoanable", isLoanable));
		}

		public static void UpdatePhysicalCopy(int copyId, string barcode, string shelfCode, string materialKind, bool isLoanable, string status)
		{
			string trimmedBarcode = (barcode ?? string.Empty).Trim();
			string trimmedShelf = (shelfCode ?? string.Empty).Trim();
			if (string.IsNullOrEmpty(trimmedBarcode) || string.IsNullOrEmpty(trimmedShelf))
				throw new InvalidOperationException("Barkod ve raf kodu zorunludur.");

			const string sql = @"UPDATE dbo.PhysicalCopies
								 SET Barcode = @Barcode, ShelfCode = @ShelfCode, MaterialKind = @MaterialKind,
									 IsLoanable = @IsLoanable, Status = @Status
								 WHERE CopyId = @CopyId";

			ExecuteNonQuery(sql,
				Param("@CopyId", copyId),
				Param("@Barcode", trimmedBarcode),
				Param("@ShelfCode", trimmedShelf),
				Param("@MaterialKind", materialKind),
				Param("@IsLoanable", isLoanable),
				Param("@Status", status));
		}

		public static void DeletePhysicalCopy(int copyId)
		{
			ExecuteNonQuery("DELETE FROM dbo.PhysicalCopies WHERE CopyId = @CopyId", Param("@CopyId", copyId));
		}

		public static void CreateCategory(string categoryName, int? parentCategoryId)
		{
			string trimmed = (categoryName ?? string.Empty).Trim();
			if (string.IsNullOrEmpty(trimmed))
				throw new InvalidOperationException("Kategori adı boş olamaz.");

			ExecuteNonQuery("INSERT INTO dbo.Categories (CategoryName, ParentCategoryId) VALUES (@Name, @ParentId)",
				Param("@Name", trimmed),
				Param("@ParentId", parentCategoryId));
		}

		#endregion

		#region Archive Items (Arsivci)

		public static DataTable GetArchiveItems(string keyword)
		{
			const string sql = @"SELECT r.ResourceId, a.ArchiveItemId, r.Title, r.Author, r.Publisher, r.PublicationYear,
										r.CategoryId, c.CategoryName, r.Description,
										a.ArchiveCode, a.CollectionName, a.DocumentDateStr,
										a.PhysicalLocation, a.DigitalFilePath, a.AccessCondition
								 FROM dbo.Resources r
								 INNER JOIN dbo.ArchiveItems a ON r.ResourceId = a.ResourceId
								 INNER JOIN dbo.Categories c ON r.CategoryId = c.CategoryId
								 WHERE r.ResourceType = N'Arsiv'
								 ORDER BY a.ArchiveCode";

			return FilterByFuzzySearch(ExecuteQuery(sql), keyword, "Title", "ArchiveCode", "CollectionName", "PhysicalLocation", "Author");
		}

		public static void CreateArchiveItem(string title, string author, string publisher, int? publicationYear, int categoryId, string description, string archiveCode, string collectionName, string documentDateStr, string physicalLocation, string digitalFilePath, string accessCondition, int createdByUserId)
		{
			if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(archiveCode) || string.IsNullOrWhiteSpace(collectionName))
				throw new InvalidOperationException("Başlık, arşiv kodu ve koleksiyon adı zorunludur.");

			using (SqlConnection connection = GetConnection())
			{
				connection.Open();
				using (SqlTransaction tx = connection.BeginTransaction())
				{
					try
					{
						int resourceId;
						using (SqlCommand resCmd = new SqlCommand(
							@"INSERT INTO dbo.Resources
							  (Title, Author, Publisher, PublicationYear, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
							  VALUES (@Title, @Author, @Publisher, @PublicationYear, @CategoryId, N'Arsiv', 0, @Description, @CreatedByUserId);
							  SELECT SCOPE_IDENTITY();",
							connection, tx))
						{
							resCmd.Parameters.Add(Param("@Title", title.Trim()));
							resCmd.Parameters.Add(Param("@Author", string.IsNullOrWhiteSpace(author) ? null : author.Trim()));
							resCmd.Parameters.Add(Param("@Publisher", string.IsNullOrWhiteSpace(publisher) ? null : publisher.Trim()));
							resCmd.Parameters.Add(Param("@PublicationYear", publicationYear));
							resCmd.Parameters.Add(Param("@CategoryId", categoryId));
							resCmd.Parameters.Add(Param("@Description", string.IsNullOrWhiteSpace(description) ? null : description.Trim()));
							resCmd.Parameters.Add(Param("@CreatedByUserId", createdByUserId));
							resourceId = Convert.ToInt32(resCmd.ExecuteScalar());
						}

						using (SqlCommand archCmd = new SqlCommand(
							@"INSERT INTO dbo.ArchiveItems
							  (ResourceId, ArchiveCode, CollectionName, DocumentDateStr, PhysicalLocation, DigitalFilePath, AccessCondition)
							  VALUES (@ResourceId, @ArchiveCode, @CollectionName, @DocDate, @Location, @DigitalPath, @Access)",
							connection, tx))
						{
							archCmd.Parameters.Add(Param("@ResourceId", resourceId));
							archCmd.Parameters.Add(Param("@ArchiveCode", archiveCode.Trim()));
							archCmd.Parameters.Add(Param("@CollectionName", collectionName.Trim()));
							archCmd.Parameters.Add(Param("@DocDate", string.IsNullOrWhiteSpace(documentDateStr) ? null : documentDateStr.Trim()));
							archCmd.Parameters.Add(Param("@Location", string.IsNullOrWhiteSpace(physicalLocation) ? null : physicalLocation.Trim()));
							archCmd.Parameters.Add(Param("@DigitalPath", string.IsNullOrWhiteSpace(digitalFilePath) ? null : digitalFilePath.Trim()));
							archCmd.Parameters.Add(Param("@Access", accessCondition));
							archCmd.ExecuteNonQuery();
						}

						tx.Commit();
					}
					catch
					{
						tx.Rollback();
						throw;
					}
				}
			}
		}

		public static void UpdateArchiveItem(int resourceId, string title, string author, string publisher, int? publicationYear, int categoryId, string description, string archiveCode, string collectionName, string documentDateStr, string physicalLocation, string digitalFilePath, string accessCondition)
		{
			if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(archiveCode) || string.IsNullOrWhiteSpace(collectionName))
				throw new InvalidOperationException("Başlık, arşiv kodu ve koleksiyon adı zorunludur.");

			using (SqlConnection connection = GetConnection())
			{
				connection.Open();
				using (SqlTransaction tx = connection.BeginTransaction())
				{
					try
					{
						using (SqlCommand resCmd = new SqlCommand(
							@"UPDATE dbo.Resources
							  SET Title = @Title, Author = @Author, Publisher = @Publisher,
								  PublicationYear = @PublicationYear, CategoryId = @CategoryId,
								  Description = @Description, UpdatedAt = SYSDATETIME()
							  WHERE ResourceId = @ResourceId AND ResourceType = N'Arsiv'",
							connection, tx))
						{
							resCmd.Parameters.Add(Param("@ResourceId", resourceId));
							resCmd.Parameters.Add(Param("@Title", title.Trim()));
							resCmd.Parameters.Add(Param("@Author", string.IsNullOrWhiteSpace(author) ? null : author.Trim()));
							resCmd.Parameters.Add(Param("@Publisher", string.IsNullOrWhiteSpace(publisher) ? null : publisher.Trim()));
							resCmd.Parameters.Add(Param("@PublicationYear", publicationYear));
							resCmd.Parameters.Add(Param("@CategoryId", categoryId));
							resCmd.Parameters.Add(Param("@Description", string.IsNullOrWhiteSpace(description) ? null : description.Trim()));
							resCmd.ExecuteNonQuery();
						}

						using (SqlCommand archCmd = new SqlCommand(
							@"UPDATE dbo.ArchiveItems
							  SET ArchiveCode = @ArchiveCode, CollectionName = @CollectionName,
								  DocumentDateStr = @DocDate, PhysicalLocation = @Location,
								  DigitalFilePath = @DigitalPath, AccessCondition = @Access
							  WHERE ResourceId = @ResourceId",
							connection, tx))
						{
							archCmd.Parameters.Add(Param("@ResourceId", resourceId));
							archCmd.Parameters.Add(Param("@ArchiveCode", archiveCode.Trim()));
							archCmd.Parameters.Add(Param("@CollectionName", collectionName.Trim()));
							archCmd.Parameters.Add(Param("@DocDate", string.IsNullOrWhiteSpace(documentDateStr) ? null : documentDateStr.Trim()));
							archCmd.Parameters.Add(Param("@Location", string.IsNullOrWhiteSpace(physicalLocation) ? null : physicalLocation.Trim()));
							archCmd.Parameters.Add(Param("@DigitalPath", string.IsNullOrWhiteSpace(digitalFilePath) ? null : digitalFilePath.Trim()));
							archCmd.Parameters.Add(Param("@Access", accessCondition));
							archCmd.ExecuteNonQuery();
						}

						tx.Commit();
					}
					catch
					{
						tx.Rollback();
						throw;
					}
				}
			}
		}

		public static void DeleteArchiveItem(int resourceId)
		{
			using (SqlConnection connection = GetConnection())
			{
				connection.Open();
				using (SqlTransaction tx = connection.BeginTransaction())
				{
					try
					{
						using (SqlCommand childCmd = new SqlCommand("DELETE FROM dbo.ArchiveItems WHERE ResourceId = @Id", connection, tx))
						{
							childCmd.Parameters.Add(Param("@Id", resourceId));
							childCmd.ExecuteNonQuery();
						}
						using (SqlCommand resCmd = new SqlCommand("DELETE FROM dbo.Resources WHERE ResourceId = @Id AND ResourceType = N'Arsiv'", connection, tx))
						{
							resCmd.Parameters.Add(Param("@Id", resourceId));
							resCmd.ExecuteNonQuery();
						}
						tx.Commit();
					}
					catch
					{
						tx.Rollback();
						throw;
					}
				}
			}
		}

		#endregion

		#region Electronic Resources (ElektronikKaynaklar)

		public static DataTable GetElectronicResources(string keyword)
		{
			const string sql = @"SELECT r.ResourceId, e.ElectronicResourceId, r.Title, r.Author, r.Publisher, r.PublicationYear,
										r.ISBN_ISSN, r.CategoryId, c.CategoryName, r.Description,
										e.SubType, e.AccessUrl, e.LicenseStartDate, e.LicenseEndDate, e.IsActive
								 FROM dbo.Resources r
								 INNER JOIN dbo.ElectronicResources e ON r.ResourceId = e.ResourceId
								 INNER JOIN dbo.Categories c ON r.CategoryId = c.CategoryId
								 WHERE r.ResourceType = N'Elektronik'
								 ORDER BY r.Title";

			return FilterByFuzzySearch(ExecuteQuery(sql), keyword, "Title", "Author", "Publisher", "SubType", "ISBN_ISSN");
		}

		public static void CreateElectronicResource(string title, string author, string publisher, int? publicationYear, string isbnIssn, int categoryId, string description, string subType, string accessUrl, DateTime licenseStart, DateTime licenseEnd, bool isActive, int createdByUserId)
		{
			if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(accessUrl))
				throw new InvalidOperationException("Başlık ve erişim URL adresi zorunludur.");
			if (licenseEnd.Date < licenseStart.Date)
				throw new InvalidOperationException("Lisans bitiş tarihi başlangıç tarihinden önce olamaz.");

			using (SqlConnection connection = GetConnection())
			{
				connection.Open();
				using (SqlTransaction tx = connection.BeginTransaction())
				{
					try
					{
						int resourceId;
						using (SqlCommand resCmd = new SqlCommand(
							@"INSERT INTO dbo.Resources
							  (Title, Author, Publisher, PublicationYear, ISBN_ISSN, CategoryId, ResourceType, EstimatedPrice, Description, CreatedByUserId)
							  VALUES (@Title, @Author, @Publisher, @PublicationYear, @ISBN_ISSN, @CategoryId, N'Elektronik', 0, @Description, @CreatedByUserId);
							  SELECT SCOPE_IDENTITY();",
							connection, tx))
						{
							resCmd.Parameters.Add(Param("@Title", title.Trim()));
							resCmd.Parameters.Add(Param("@Author", string.IsNullOrWhiteSpace(author) ? null : author.Trim()));
							resCmd.Parameters.Add(Param("@Publisher", string.IsNullOrWhiteSpace(publisher) ? null : publisher.Trim()));
							resCmd.Parameters.Add(Param("@PublicationYear", publicationYear));
							resCmd.Parameters.Add(Param("@ISBN_ISSN", string.IsNullOrWhiteSpace(isbnIssn) ? null : isbnIssn.Trim()));
							resCmd.Parameters.Add(Param("@CategoryId", categoryId));
							resCmd.Parameters.Add(Param("@Description", string.IsNullOrWhiteSpace(description) ? null : description.Trim()));
							resCmd.Parameters.Add(Param("@CreatedByUserId", createdByUserId));
							resourceId = Convert.ToInt32(resCmd.ExecuteScalar());
						}

						using (SqlCommand elCmd = new SqlCommand(
							@"INSERT INTO dbo.ElectronicResources
							  (ResourceId, SubType, AccessUrl, LicenseStartDate, LicenseEndDate, IsActive)
							  VALUES (@ResourceId, @SubType, @AccessUrl, @StartDate, @EndDate, @IsActive)",
							connection, tx))
						{
							elCmd.Parameters.Add(Param("@ResourceId", resourceId));
							elCmd.Parameters.Add(Param("@SubType", subType));
							elCmd.Parameters.Add(Param("@AccessUrl", accessUrl.Trim()));
							elCmd.Parameters.Add(Param("@StartDate", licenseStart.Date));
							elCmd.Parameters.Add(Param("@EndDate", licenseEnd.Date));
							elCmd.Parameters.Add(Param("@IsActive", isActive));
							elCmd.ExecuteNonQuery();
						}

						tx.Commit();
					}
					catch
					{
						tx.Rollback();
						throw;
					}
				}
			}
		}

		public static void UpdateElectronicResource(int resourceId, string title, string author, string publisher, int? publicationYear, string isbnIssn, int categoryId, string description, string subType, string accessUrl, DateTime licenseStart, DateTime licenseEnd, bool isActive)
		{
			if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(accessUrl))
				throw new InvalidOperationException("Başlık ve erişim URL adresi zorunludur.");
			if (licenseEnd.Date < licenseStart.Date)
				throw new InvalidOperationException("Lisans bitiş tarihi başlangıç tarihinden önce olamaz.");

			using (SqlConnection connection = GetConnection())
			{
				connection.Open();
				using (SqlTransaction tx = connection.BeginTransaction())
				{
					try
					{
						using (SqlCommand resCmd = new SqlCommand(
							@"UPDATE dbo.Resources
							  SET Title = @Title, Author = @Author, Publisher = @Publisher,
								  PublicationYear = @PublicationYear, ISBN_ISSN = @ISBN_ISSN,
								  CategoryId = @CategoryId, Description = @Description, UpdatedAt = SYSDATETIME()
							  WHERE ResourceId = @ResourceId AND ResourceType = N'Elektronik'",
							connection, tx))
						{
							resCmd.Parameters.Add(Param("@ResourceId", resourceId));
							resCmd.Parameters.Add(Param("@Title", title.Trim()));
							resCmd.Parameters.Add(Param("@Author", string.IsNullOrWhiteSpace(author) ? null : author.Trim()));
							resCmd.Parameters.Add(Param("@Publisher", string.IsNullOrWhiteSpace(publisher) ? null : publisher.Trim()));
							resCmd.Parameters.Add(Param("@PublicationYear", publicationYear));
							resCmd.Parameters.Add(Param("@ISBN_ISSN", string.IsNullOrWhiteSpace(isbnIssn) ? null : isbnIssn.Trim()));
							resCmd.Parameters.Add(Param("@CategoryId", categoryId));
							resCmd.Parameters.Add(Param("@Description", string.IsNullOrWhiteSpace(description) ? null : description.Trim()));
							resCmd.ExecuteNonQuery();
						}

						using (SqlCommand elCmd = new SqlCommand(
							@"UPDATE dbo.ElectronicResources
							  SET SubType = @SubType, AccessUrl = @AccessUrl,
								  LicenseStartDate = @StartDate, LicenseEndDate = @EndDate, IsActive = @IsActive
							  WHERE ResourceId = @ResourceId",
							connection, tx))
						{
							elCmd.Parameters.Add(Param("@ResourceId", resourceId));
							elCmd.Parameters.Add(Param("@SubType", subType));
							elCmd.Parameters.Add(Param("@AccessUrl", accessUrl.Trim()));
							elCmd.Parameters.Add(Param("@StartDate", licenseStart.Date));
							elCmd.Parameters.Add(Param("@EndDate", licenseEnd.Date));
							elCmd.Parameters.Add(Param("@IsActive", isActive));
							elCmd.ExecuteNonQuery();
						}

						tx.Commit();
					}
					catch
					{
						tx.Rollback();
						throw;
					}
				}
			}
		}

		public static void DeleteElectronicResource(int resourceId)
		{
			using (SqlConnection connection = GetConnection())
			{
				connection.Open();
				using (SqlTransaction tx = connection.BeginTransaction())
				{
					try
					{
						using (SqlCommand childCmd = new SqlCommand("DELETE FROM dbo.ElectronicResources WHERE ResourceId = @Id", connection, tx))
						{
							childCmd.Parameters.Add(Param("@Id", resourceId));
							childCmd.ExecuteNonQuery();
						}
						using (SqlCommand resCmd = new SqlCommand("DELETE FROM dbo.Resources WHERE ResourceId = @Id AND ResourceType = N'Elektronik'", connection, tx))
						{
							resCmd.Parameters.Add(Param("@Id", resourceId));
							resCmd.ExecuteNonQuery();
						}
						tx.Commit();
					}
					catch
					{
						tx.Rollback();
						throw;
					}
				}
			}
		}

		#endregion

		#region Requests & Purchasing (SatinAlma)

		public static DataTable GetAllResourceRequests(string statusFilter)
		{
			return GetAllResourceRequests(statusFilter, null);
		}

		public static DataTable GetAllResourceRequests(string statusFilter, string keyword)
		{
			const string sql = @"SELECT rr.RequestId, rr.RequestedByUserId, u.FullName AS RequestedBy, u.Email,
										rr.Title, rr.Author, rr.Publisher, rr.ISBN_ISSN,
										rr.SuggestedType, rr.Justification, rr.Status, rr.CreatedAt
								 FROM dbo.ResourceRequests rr
								 INNER JOIN dbo.Users u ON rr.RequestedByUserId = u.UserId
								 WHERE (@Status IS NULL OR rr.Status = @Status)
								 ORDER BY rr.CreatedAt DESC";

			SqlParameter statusParam = new SqlParameter("@Status", SqlDbType.NVarChar, 25);
			statusParam.Value = string.IsNullOrWhiteSpace(statusFilter) ? (object)DBNull.Value : statusFilter.Trim();

			return FilterByFuzzySearch(
				ExecuteQuery(sql, statusParam),
				keyword,
				"Title", "Author", "Publisher", "ISBN_ISSN", "RequestedBy", "Justification", "SuggestedType");
		}

		private static bool IsValidRequestStatus(string status)
		{
			return status == "Beklemede"
				|| status == "Onaylandi"
				|| status == "Reddedildi"
				|| status == "Satinalmada"
				|| status == "Tamamlandi";
		}

		private static void QueueRequestStatusMail(SqlConnection connection, SqlTransaction tx, int userId, string toEmail, string title, string newStatus)
		{
			if (string.IsNullOrWhiteSpace(toEmail))
				return;

			string subject;
			string body;
			switch (newStatus)
			{
				case "Onaylandi":
					subject = "Kaynak Talebiniz Onaylandı";
					body = "\"" + title + "\" için oluşturduğunuz kaynak talebi onaylanmıştır.";
					break;
				case "Reddedildi":
					subject = "Kaynak Talebiniz Hakkında";
					body = "\"" + title + "\" için oluşturduğunuz kaynak talebi reddedilmiştir.";
					break;
				case "Satinalmada":
					subject = "Kaynak Talebiniz Satın Alma Sürecinde";
					body = "\"" + title + "\" için oluşturduğunuz kaynak talebi satın alma sürecine alınmıştır.";
					break;
				case "Tamamlandi":
					subject = "Talep Ettiğiniz Kaynak Tamamlandı";
					body = "\"" + title + "\" için oluşturduğunuz kaynak talebi tamamlanmıştır.";
					break;
				default:
					return;
			}

			using (SqlCommand mailCmd = new SqlCommand(
				@"INSERT INTO dbo.MailQueue (UserId, ToEmail, MailType, Subject, Body)
				  VALUES (@UserId, @ToEmail, N'Bilgi', @Subject, @Body)",
				connection, tx))
			{
				mailCmd.Parameters.Add(Param("@UserId", userId));
				mailCmd.Parameters.Add(Param("@ToEmail", toEmail));
				mailCmd.Parameters.Add(Param("@Subject", subject));
				mailCmd.Parameters.Add(Param("@Body", body));
				mailCmd.ExecuteNonQuery();
			}
		}

		public static void UpdateResourceRequestStatus(int requestId, string status)
		{
			if (!IsValidRequestStatus(status))
				throw new InvalidOperationException("Geçersiz kaynak talebi durumu seçildi.");

			using (SqlConnection connection = GetConnection())
			{
				connection.Open();
				using (SqlTransaction tx = connection.BeginTransaction())
				{
					try
					{
						int requestedByUserId;
						string email;
						string title;
						string currentStatus;

						using (SqlCommand selectCmd = new SqlCommand(
							@"SELECT rr.RequestedByUserId, u.Email, rr.Title, rr.Status
							  FROM dbo.ResourceRequests rr WITH (UPDLOCK, HOLDLOCK)
							  INNER JOIN dbo.Users u ON rr.RequestedByUserId = u.UserId
							  WHERE rr.RequestId = @RequestId",
							connection, tx))
						{
							selectCmd.Parameters.Add(Param("@RequestId", requestId));
							using (SqlDataReader reader = selectCmd.ExecuteReader())
							{
								if (!reader.Read())
									throw new InvalidOperationException("Kaynak talebi bulunamadı.");

								requestedByUserId = Convert.ToInt32(reader["RequestedByUserId"]);
								email = Convert.ToString(reader["Email"]);
								title = Convert.ToString(reader["Title"]);
								currentStatus = Convert.ToString(reader["Status"]);
							}
						}

						if (string.Equals(currentStatus, status, StringComparison.OrdinalIgnoreCase))
							throw new InvalidOperationException("Bu talep zaten '" + currentStatus + "' durumunda.");

						if (status == "Reddedildi" || status == "Beklemede")
						{
							using (SqlCommand activeOrderCmd = new SqlCommand(
								"SELECT COUNT(*) FROM dbo.PurchaseOrders WHERE RequestId = @RequestId AND Status = N'SiparisVerildi'",
								connection, tx))
							{
								activeOrderCmd.Parameters.Add(Param("@RequestId", requestId));
								if (Convert.ToInt32(activeOrderCmd.ExecuteScalar()) > 0)
									throw new InvalidOperationException("Bu talebe bağlı aktif satın alma siparişi varken durumu değiştirilemez; önce siparişi iptal edin veya teslim alın.");
							}
						}

						using (SqlCommand updateCmd = new SqlCommand(
							"UPDATE dbo.ResourceRequests SET Status = @Status WHERE RequestId = @RequestId",
							connection, tx))
						{
							updateCmd.Parameters.Add(Param("@Status", status));
							updateCmd.Parameters.Add(Param("@RequestId", requestId));
							updateCmd.ExecuteNonQuery();
						}

						QueueRequestStatusMail(connection, tx, requestedByUserId, email, title, status);
						tx.Commit();
					}
					catch
					{
						tx.Rollback();
						throw;
					}
				}
			}
		}

		public static void DeleteResourceRequestByStaff(int requestId)
		{
			using (SqlConnection connection = GetConnection())
			{
				connection.Open();
				using (SqlTransaction tx = connection.BeginTransaction())
				{
					try
					{
						using (SqlCommand orderCheckCmd = new SqlCommand(
							"SELECT COUNT(*) FROM dbo.PurchaseOrders WHERE RequestId = @RequestId",
							connection, tx))
						{
							orderCheckCmd.Parameters.Add(Param("@RequestId", requestId));
							if (Convert.ToInt32(orderCheckCmd.ExecuteScalar()) > 0)
								throw new InvalidOperationException("Bu talebe bağlı satın alma siparişi bulunduğu için talep silinemez.");
						}

						int affected;
						using (SqlCommand deleteCmd = new SqlCommand(
							"DELETE FROM dbo.ResourceRequests WHERE RequestId = @RequestId",
							connection, tx))
						{
							deleteCmd.Parameters.Add(Param("@RequestId", requestId));
							affected = deleteCmd.ExecuteNonQuery();
						}

						if (affected == 0)
							throw new InvalidOperationException("Silinecek kaynak talebi bulunamadı.");

						tx.Commit();
					}
					catch
					{
						tx.Rollback();
						throw;
					}
				}
			}
		}

		public static DataTable GetPurchaseOrders(string statusFilter)
		{
			const string sql = @"SELECT po.OrderId, po.RequestId, u.FullName AS CreatedBy, po.SupplierName,
										po.ResourceTitle, po.Quantity, po.UnitPrice,
										(po.Quantity * po.UnitPrice) AS TotalPrice,
										po.OrderDate, po.DeliveredDate, po.Status
								 FROM dbo.PurchaseOrders po
								 INNER JOIN dbo.Users u ON po.CreatedByUserId = u.UserId
								 WHERE (@Status IS NULL OR po.Status = @Status)
								 ORDER BY po.OrderDate DESC";

			SqlParameter statusParam = new SqlParameter("@Status", SqlDbType.NVarChar, 25);
			statusParam.Value = string.IsNullOrWhiteSpace(statusFilter) ? (object)DBNull.Value : statusFilter.Trim();

			return ExecuteQuery(sql, statusParam);
		}

		public static void CreatePurchaseOrder(int? requestId, int createdByUserId, string supplierName, string resourceTitle, int quantity, decimal unitPrice)
		{
			if (string.IsNullOrWhiteSpace(supplierName) || string.IsNullOrWhiteSpace(resourceTitle))
				throw new InvalidOperationException("Tedarikçi adı ve kaynak başlığı zorunludur.");
			if (quantity < 1)
				throw new InvalidOperationException("Sipariş adedi en az 1 olmalıdır.");

			using (SqlConnection connection = GetConnection())
			{
				connection.Open();
				using (SqlTransaction tx = connection.BeginTransaction())
				{
					try
					{
						int requestedByUserId = 0;
						string requesterEmail = null;
						string reqTitle = null;
						string reqStatus = null;

						if (requestId.HasValue)
						{
							using (SqlCommand reqSelectCmd = new SqlCommand(
								@"SELECT rr.RequestedByUserId, u.Email, rr.Title, rr.Status
								  FROM dbo.ResourceRequests rr WITH (UPDLOCK, HOLDLOCK)
								  INNER JOIN dbo.Users u ON rr.RequestedByUserId = u.UserId
								  WHERE rr.RequestId = @RequestId",
								connection, tx))
							{
								reqSelectCmd.Parameters.Add(Param("@RequestId", requestId.Value));
								using (SqlDataReader reader = reqSelectCmd.ExecuteReader())
								{
									if (!reader.Read())
										throw new InvalidOperationException("Bağlı kaynak talebi bulunamadı.");

									requestedByUserId = Convert.ToInt32(reader["RequestedByUserId"]);
									requesterEmail = Convert.ToString(reader["Email"]);
									reqTitle = Convert.ToString(reader["Title"]);
									reqStatus = Convert.ToString(reader["Status"]);
								}
							}

							if (reqStatus == "Reddedildi" || reqStatus == "Tamamlandi")
								throw new InvalidOperationException("Reddedilmiş veya tamamlanmış bir talep için satın alma siparişi oluşturulamaz.");
						}

						using (SqlCommand orderCmd = new SqlCommand(
							@"INSERT INTO dbo.PurchaseOrders
							  (RequestId, CreatedByUserId, SupplierName, ResourceTitle, Quantity, UnitPrice, Status)
							  VALUES (@RequestId, @CreatedByUserId, @SupplierName, @ResourceTitle, @Quantity, @UnitPrice, N'SiparisVerildi')",
							connection, tx))
						{
							orderCmd.Parameters.Add(Param("@RequestId", requestId));
							orderCmd.Parameters.Add(Param("@CreatedByUserId", createdByUserId));
							orderCmd.Parameters.Add(Param("@SupplierName", supplierName.Trim()));
							orderCmd.Parameters.Add(Param("@ResourceTitle", resourceTitle.Trim()));
							orderCmd.Parameters.Add(Param("@Quantity", quantity));
							orderCmd.Parameters.Add(Param("@UnitPrice", unitPrice));
							orderCmd.ExecuteNonQuery();
						}

						if (requestId.HasValue)
						{
							using (SqlCommand reqCmd = new SqlCommand(
								"UPDATE dbo.ResourceRequests SET Status = N'Satinalmada' WHERE RequestId = @RequestId",
								connection, tx))
							{
								reqCmd.Parameters.Add(Param("@RequestId", requestId.Value));
								reqCmd.ExecuteNonQuery();
							}

							if (!string.Equals(reqStatus, "Satinalmada", StringComparison.OrdinalIgnoreCase))
								QueueRequestStatusMail(connection, tx, requestedByUserId, requesterEmail, reqTitle, "Satinalmada");
						}

						tx.Commit();
					}
					catch
					{
						tx.Rollback();
						throw;
					}
				}
			}
		}

		public static void UpdatePurchaseOrderStatus(int orderId, string status)
		{
			using (SqlConnection connection = GetConnection())
			{
				connection.Open();
				using (SqlTransaction tx = connection.BeginTransaction())
				{
					try
					{
						int? linkedRequestId = null;
						int requestedByUserId = 0;
						string requesterEmail = null;
						string reqTitle = null;
						string reqStatus = null;

						using (SqlCommand selectCmd = new SqlCommand(
							@"SELECT po.RequestId, rr.RequestedByUserId, u.Email, rr.Title, rr.Status
							  FROM dbo.PurchaseOrders po WITH (UPDLOCK, HOLDLOCK)
							  LEFT JOIN dbo.ResourceRequests rr ON po.RequestId = rr.RequestId
							  LEFT JOIN dbo.Users u ON rr.RequestedByUserId = u.UserId
							  WHERE po.OrderId = @OrderId",
							connection, tx))
						{
							selectCmd.Parameters.Add(Param("@OrderId", orderId));
							using (SqlDataReader reader = selectCmd.ExecuteReader())
							{
								if (!reader.Read())
									throw new InvalidOperationException("Satın alma siparişi bulunamadı.");

								if (reader["RequestId"] != DBNull.Value)
								{
									linkedRequestId = Convert.ToInt32(reader["RequestId"]);
									requestedByUserId = Convert.ToInt32(reader["RequestedByUserId"]);
									requesterEmail = Convert.ToString(reader["Email"]);
									reqTitle = Convert.ToString(reader["Title"]);
									reqStatus = Convert.ToString(reader["Status"]);
								}
							}
						}

						using (SqlCommand updateCmd = new SqlCommand(
							@"UPDATE dbo.PurchaseOrders
							  SET Status = @Status,
								  DeliveredDate = CASE WHEN @Status = N'TeslimAlindi' THEN SYSDATETIME() ELSE DeliveredDate END
							  WHERE OrderId = @OrderId",
							connection, tx))
						{
							updateCmd.Parameters.Add(Param("@OrderId", orderId));
							updateCmd.Parameters.Add(Param("@Status", status));
							updateCmd.ExecuteNonQuery();
						}

						if (linkedRequestId.HasValue)
						{
							if (status == "TeslimAlindi")
							{
								using (SqlCommand reqCmd = new SqlCommand(
									"UPDATE dbo.ResourceRequests SET Status = N'Tamamlandi' WHERE RequestId = @RequestId",
									connection, tx))
								{
									reqCmd.Parameters.Add(Param("@RequestId", linkedRequestId.Value));
									reqCmd.ExecuteNonQuery();
								}

								if (!string.Equals(reqStatus, "Tamamlandi", StringComparison.OrdinalIgnoreCase))
									QueueRequestStatusMail(connection, tx, requestedByUserId, requesterEmail, reqTitle, "Tamamlandi");
							}
							else if (status == "Iptal" && string.Equals(reqStatus, "Satinalmada", StringComparison.OrdinalIgnoreCase))
							{
								using (SqlCommand remainingCmd = new SqlCommand(
									@"SELECT COUNT(*) FROM dbo.PurchaseOrders
									  WHERE RequestId = @RequestId AND Status IN (N'SiparisVerildi', N'TeslimAlindi')",
									connection, tx))
								{
									remainingCmd.Parameters.Add(Param("@RequestId", linkedRequestId.Value));
									if (Convert.ToInt32(remainingCmd.ExecuteScalar()) == 0)
									{
										using (SqlCommand revertCmd = new SqlCommand(
											"UPDATE dbo.ResourceRequests SET Status = N'Onaylandi' WHERE RequestId = @RequestId",
											connection, tx))
										{
											revertCmd.Parameters.Add(Param("@RequestId", linkedRequestId.Value));
											revertCmd.ExecuteNonQuery();
										}
									}
								}
							}
						}

						tx.Commit();
					}
					catch
					{
						tx.Rollback();
						throw;
					}
				}
			}
		}

		#endregion

		#region Admin: Users, Rules, Reports & MailQueue (Yonetici)

		public static DataTable GetAllUsers(string keyword)
		{
			const string sql = @"SELECT u.UserId, u.FullName, u.Email, u.StudentOrStaffNo, u.Phone,
										u.RoleId, r.RoleName, u.MemberRuleId, mr.RuleName,
										u.IsActive, u.MustChangePassword, u.CreatedAt
								 FROM dbo.Users u
								 INNER JOIN dbo.Roles r ON u.RoleId = r.RoleId
								 INNER JOIN dbo.MemberRules mr ON u.MemberRuleId = mr.MemberRuleId
								 ORDER BY u.RoleId, u.FullName";

			return FilterByFuzzySearch(ExecuteQuery(sql), keyword, "FullName", "Email", "StudentOrStaffNo", "RoleName", "RuleName");
		}

		public static void CreateUserByAdmin(string fullName, string email, string tempPassword, string studentOrStaffNo, string phone, int roleId, int memberRuleId, bool mustChangePassword)
		{
			if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(tempPassword))
				throw new InvalidOperationException("Ad soyad, e-posta ve geçici şifre zorunludur.");

			const string sql = @"INSERT INTO dbo.Users
								 (FullName, Email, PasswordHash, StudentOrStaffNo, Phone, RoleId, MemberRuleId, IsActive, MustChangePassword)
								 VALUES (@FullName, @Email, @PasswordHash, @StudentOrStaffNo, @Phone, @RoleId, @MemberRuleId, 1, @MustChange)";

			ExecuteNonQuery(sql,
				Param("@FullName", fullName.Trim()),
				Param("@Email", NormalizeEmail(email)),
				Param("@PasswordHash", HashPassword(tempPassword)),
				Param("@StudentOrStaffNo", string.IsNullOrWhiteSpace(studentOrStaffNo) ? null : studentOrStaffNo.Trim()),
				Param("@Phone", string.IsNullOrWhiteSpace(phone) ? null : phone.Trim()),
				Param("@RoleId", roleId),
				Param("@MemberRuleId", memberRuleId),
				Param("@MustChange", mustChangePassword));
		}

		public static void UpdateUserByAdmin(int userId, string fullName, string email, string studentOrStaffNo, string phone, int roleId, int memberRuleId, bool isActive)
		{
			if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
				throw new InvalidOperationException("Ad soyad ve e-posta zorunludur.");

			const string sql = @"UPDATE dbo.Users
								 SET FullName = @FullName, Email = @Email, StudentOrStaffNo = @StudentOrStaffNo,
									 Phone = @Phone, RoleId = @RoleId, MemberRuleId = @MemberRuleId,
									 IsActive = @IsActive, UpdatedAt = SYSDATETIME()
								 WHERE UserId = @UserId";

			ExecuteNonQuery(sql,
				Param("@UserId", userId),
				Param("@FullName", fullName.Trim()),
				Param("@Email", NormalizeEmail(email)),
				Param("@StudentOrStaffNo", string.IsNullOrWhiteSpace(studentOrStaffNo) ? null : studentOrStaffNo.Trim()),
				Param("@Phone", string.IsNullOrWhiteSpace(phone) ? null : phone.Trim()),
				Param("@RoleId", roleId),
				Param("@MemberRuleId", memberRuleId),
				Param("@IsActive", isActive));
		}

		public static void AdminResetUserPassword(int userId, string tempPassword, bool mustChangePassword)
		{
			if (string.IsNullOrEmpty(tempPassword))
				throw new InvalidOperationException("Yeni geçici şifre boş olamaz.");

			ExecuteNonQuery(
				"UPDATE dbo.Users SET PasswordHash = @Hash, MustChangePassword = @MustChange, UpdatedAt = SYSDATETIME() WHERE UserId = @UserId",
				Param("@UserId", userId),
				Param("@Hash", HashPassword(tempPassword)),
				Param("@MustChange", mustChangePassword));
		}

		public static void UpdateMemberRule(int memberRuleId, int maxBookLoans, int bookLoanDays, int bookRenewalDays, int maxMultimediaLoans, int multimediaLoanDays, int multimediaRenewalDays, int maxReserveLoans, int reserveLoanHours, int reserveRenewalHours, int maxRenewalsPerItem, int recallAfterDays, decimal processingFeeAmount, int bookLostAfterDays, int multimediaLostAfterDays)
		{
			const string sql = @"UPDATE dbo.MemberRules
								 SET MaxBookLoans = @MaxBookLoans, BookLoanDays = @BookLoanDays, BookRenewalDays = @BookRenewalDays,
									 MaxMultimediaLoans = @MaxMultimediaLoans, MultimediaLoanDays = @MultimediaLoanDays, MultimediaRenewalDays = @MultimediaRenewalDays,
									 MaxReserveLoans = @MaxReserveLoans, ReserveLoanHours = @ReserveLoanHours, ReserveRenewalHours = @ReserveRenewalHours,
									 MaxRenewalsPerItem = @MaxRenewalsPerItem, RecallAfterDays = @RecallAfterDays,
									 ProcessingFeeAmount = @ProcessingFeeAmount,
									 BookLostAfterDays = @BookLostAfterDays, MultimediaLostAfterDays = @MultimediaLostAfterDays
								 WHERE MemberRuleId = @MemberRuleId";

			ExecuteNonQuery(sql,
				Param("@MemberRuleId", memberRuleId),
				Param("@MaxBookLoans", maxBookLoans),
				Param("@BookLoanDays", bookLoanDays),
				Param("@BookRenewalDays", bookRenewalDays),
				Param("@MaxMultimediaLoans", maxMultimediaLoans),
				Param("@MultimediaLoanDays", multimediaLoanDays),
				Param("@MultimediaRenewalDays", multimediaRenewalDays),
				Param("@MaxReserveLoans", maxReserveLoans),
				Param("@ReserveLoanHours", reserveLoanHours),
				Param("@ReserveRenewalHours", reserveRenewalHours),
				Param("@MaxRenewalsPerItem", maxRenewalsPerItem),
				Param("@RecallAfterDays", recallAfterDays),
				Param("@ProcessingFeeAmount", processingFeeAmount),
				Param("@BookLostAfterDays", bookLostAfterDays),
				Param("@MultimediaLostAfterDays", multimediaLostAfterDays));
		}

		public static DataTable GetEmailDomainRules()
		{
			const string sql = @"SELECT d.DomainRuleId, d.DomainName, d.DefaultRoleId, r.RoleName,
										d.DefaultMemberRuleId, mr.RuleName, d.IsSelfRegistrationAllowed, d.IsActive
								 FROM dbo.EmailDomainRules d
								 INNER JOIN dbo.Roles r ON d.DefaultRoleId = r.RoleId
								 INNER JOIN dbo.MemberRules mr ON d.DefaultMemberRuleId = mr.MemberRuleId
								 ORDER BY d.DomainRuleId";
			return ExecuteQuery(sql);
		}

		public static void CreateEmailDomainRule(string domainName, int defaultRoleId, int defaultMemberRuleId, bool isSelfRegAllowed, bool isActive)
		{
			string normalized = (domainName ?? string.Empty).Trim().ToLowerInvariant();
			if (string.IsNullOrEmpty(normalized) || !normalized.StartsWith("@"))
				throw new InvalidOperationException("Alan adı '@' ile başlamalıdır (ör. @isik.edu.tr).");

			ExecuteNonQuery(
				@"INSERT INTO dbo.EmailDomainRules (DomainName, DefaultRoleId, DefaultMemberRuleId, IsSelfRegistrationAllowed, IsActive)
				  VALUES (@Domain, @RoleId, @RuleId, @Allow, @Active)",
				Param("@Domain", normalized),
				Param("@RoleId", defaultRoleId),
				Param("@RuleId", defaultMemberRuleId),
				Param("@Allow", isSelfRegAllowed),
				Param("@Active", isActive));
		}

		public static void UpdateEmailDomainRule(int domainRuleId, int defaultRoleId, int defaultMemberRuleId, bool isSelfRegAllowed, bool isActive)
		{
			ExecuteNonQuery(
				@"UPDATE dbo.EmailDomainRules
				  SET DefaultRoleId = @RoleId, DefaultMemberRuleId = @RuleId,
					  IsSelfRegistrationAllowed = @Allow, IsActive = @Active
				  WHERE DomainRuleId = @Id",
				Param("@Id", domainRuleId),
				Param("@RoleId", defaultRoleId),
				Param("@RuleId", defaultMemberRuleId),
				Param("@Allow", isSelfRegAllowed),
				Param("@Active", isActive));
		}

		public static DataRow GetSystemSummaryStats()
		{
			const string sql = @"SELECT
				(SELECT COUNT(*) FROM dbo.Resources) AS TotalResources,
				(SELECT COUNT(*) FROM dbo.PhysicalCopies) AS TotalCopies,
				(SELECT COUNT(*) FROM dbo.PhysicalCopies WHERE Status = N'Rafta') AS CopiesOnShelf,
				(SELECT COUNT(*) FROM dbo.Loans WHERE ReturnDate IS NULL) AS ActiveLoans,
				(SELECT COUNT(*) FROM dbo.Loans WHERE ReturnDate IS NULL AND DueDate < SYSDATETIME()) AS OverdueLoans,
				(SELECT COUNT(*) FROM dbo.Fines WHERE IsPaid = 0) AS UnpaidFinesCount,
				(SELECT ISNULL(SUM(Amount), 0) FROM dbo.Fines WHERE IsPaid = 0) AS UnpaidFinesTotal,
				(SELECT COUNT(*) FROM dbo.ResourceRequests WHERE Status = N'Beklemede') AS PendingRequests,
				(SELECT COUNT(*) FROM dbo.DamagedItemReports WHERE IsResolved = 0) AS OpenDamageReports,
				(SELECT COUNT(*) FROM dbo.MailQueue WHERE IsSent = 0) AS UnsentMails,
				(SELECT COUNT(*) FROM dbo.Users WHERE IsActive = 1) AS ActiveUsers";

			DataTable table = ExecuteQuery(sql);
			return table.Rows.Count > 0 ? table.Rows[0] : null;
		}

		public static DataTable GetMailQueue(bool unsentOnly)
		{
			const string sql = @"SELECT MailId, UserId, ToEmail, MailType, Subject, Body, IsSent, ErrorMessage, CreatedAt, SentAt
								 FROM dbo.MailQueue
								 WHERE (@UnsentOnly = 0 OR IsSent = 0)
								 ORDER BY IsSent ASC, CreatedAt DESC";
			return ExecuteQuery(sql, Param("@UnsentOnly", unsentOnly));
		}

		public static void MarkMailSent(int mailId)
		{
			ExecuteNonQuery(
				"UPDATE dbo.MailQueue SET IsSent = 1, SentAt = SYSDATETIME(), ErrorMessage = NULL WHERE MailId = @MailId",
				Param("@MailId", mailId));
		}

		#endregion
	}
}
