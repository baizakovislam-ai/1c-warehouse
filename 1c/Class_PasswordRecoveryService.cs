using System;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Net;

namespace _1c
{
    // Класс для восстановления пароля и подтверждения актуальности почты
    public class Class_PasswordRecoveryService
    {
        private readonly string _connectionString;
        private readonly TimeSpan _codeLifetime = TimeSpan.FromMinutes(15);

        public Class_PasswordRecoveryService(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Генерация и отправка кода для восстановления пароля
        public bool SendResetCode(string email)
        {
            string resetCode = new Random().Next(100000, 999999).ToString();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string updateQuery = @"
                    UPDATE Users
                    SET ResetCode = @Code,
                        ResetCodeCreatedAt = @CreatedAt
                    WHERE Email = @Email";

                using (SqlCommand cmd = new SqlCommand(updateQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@Code", resetCode);
                    cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Email", email);

                    if (cmd.ExecuteNonQuery() == 0)
                        return false; // Email не найден
                }
            }

            return SendEmail(email, resetCode);
        }

        // Отправка письма с кодом восстановления пароля
        private bool SendEmail(string email, string code)
        {
            try
            {
                SmtpClient client = new SmtpClient("smtp.gmail.com", 587)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential("rasulovislam.20051507@gmail.com", "Islam2005.")
                };

                MailMessage message = new MailMessage("rasulovislam.20051507@gmail.com", email)
                {
                    Subject = "Код для восстановления пароля",
                    Body = $"Ваш код восстановления: {code}\nОн действителен в течение 15 минут."
                };

                client.Send(message);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Генерация и отправка кода подтверждения почты (например, при регистрации)
        public bool SendConfirmationCode(string email)
        {
            string confirmationCode = new Random().Next(100000, 999999).ToString();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string updateQuery = @"
                    UPDATE Users
                    SET ResetCode = @Code,
                        ResetCodeCreatedAt = @CreatedAt
                    WHERE Email = @Email";

                using (SqlCommand cmd = new SqlCommand(updateQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@Code", confirmationCode);
                    cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Email", email);

                    if (cmd.ExecuteNonQuery() == 0)
                        return false; // Email не найден
                }
            }

            return SendConfirmationEmail(email, confirmationCode);
        }

        public string GenerateConfirmationCodeAndSend(string email)
        {
            string confirmationCode = new Random().Next(100000, 999999).ToString();

            bool sent = SendConfirmationEmail(email, confirmationCode);

            if (sent)
                return confirmationCode;
            else
                return null;
        }


        // Отправка письма с кодом подтверждения почты
        private bool SendConfirmationEmail(string email, string code)
        {
            try
            {
                SmtpClient client = new SmtpClient("smtp.gmail.com", 587)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential("1caltpractic@gmail.com", "666strongPassword666")
                };

                MailMessage message = new MailMessage("1caltpractic@gmail.com", email)
                {
                    Subject = "Код подтверждения почты",
                    Body = $"Ваш код подтверждения регистрации: {code}\nОн действителен в течение 15 минут."
                };

                client.Send(message);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Универсальная проверка кода (для сброса пароля и подтверждения почты)
        public bool IsCodeValid(string email, string inputCode)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string selectQuery = @"
                    SELECT ResetCode, ResetCodeCreatedAt
                    FROM Users
                    WHERE Email = @Email";

                using (SqlCommand cmd = new SqlCommand(selectQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string code = reader["ResetCode"]?.ToString();
                            DateTime createdAt = reader["ResetCodeCreatedAt"] == DBNull.Value
                                ? DateTime.MinValue
                                : (DateTime)reader["ResetCodeCreatedAt"];

                            if (code == inputCode && DateTime.Now - createdAt <= _codeLifetime)
                                return true;
                        }
                    }
                }
            }

            return false;
        }

        // Сброс пароля (пользователь уже ввёл новый пароль сам)
        public bool ResetPassword(string email, string inputCode, string newPassword)
        {
            if (!IsCodeValid(email, inputCode))
                return false;

            string hashedPassword = Class_PasswordHasher.Hash(newPassword);

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string updateQuery = @"
                    UPDATE Users
                    SET PasswordHash = @Hash,
                        ResetCode = NULL,
                        ResetCodeCreatedAt = NULL
                    WHERE Email = @Email";

                using (SqlCommand cmd = new SqlCommand(updateQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@Hash", hashedPassword);
                    cmd.Parameters.AddWithValue("@Email", email);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }


        // Метод: отправить код на почту БЕЗ обращения к БД (для регистрации)
        public string GenerateAndSendConfirmationCode(string email)
        {
            string code = new Random().Next(100000, 999999).ToString();

            bool success = SendEmailWithoutDb(email, code);

            return success ? code : null;
        }

        // Приватный метод: просто отправить письмо без всяких SQL
        private bool SendEmailWithoutDb(string email, string code)
        {
            try
            {
                SmtpClient client = new SmtpClient("smtp.gmail.com", 587)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential("1caltpractic@gmail.com", "rfeg qkku guwp qxso")
                };

                MailMessage message = new MailMessage("1caltpractic@gmail.com", email)
                {
                    Subject = "Код подтверждения регистрации",
                    Body = $"Ваш код подтверждения: {code}\nОн действителен в течение 15 минут."
                };

                client.Send(message);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Очистка кода после подтверждения почты (подтверждение email)
        public bool ConfirmEmail(string email)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string updateQuery = @"
                    UPDATE Users
                    SET ResetCode = NULL,
                        ResetCodeCreatedAt = NULL
                    WHERE Email = @Email";

                using (SqlCommand cmd = new SqlCommand(updateQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
