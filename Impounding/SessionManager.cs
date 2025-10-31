using System;
using System.Configuration;
using Impounding.Models;

namespace Impounding
{
    /// <summary>
    /// Manages user session state, authentication, and authorization
    /// </summary>
    public static class SessionManager
    {
        private static User _currentUser;
        private static DateTime _loginTime;
        private static int _sessionTimeoutMinutes = 30;

        /// <summary>
        /// Currently logged in user
        /// </summary>
        public static User CurrentUser
        {
            get { return _currentUser; }
            set
            {
                _currentUser = value;
                if (value != null)
                {
                    _loginTime = DateTime.Now;
                }
            }
        }

        /// <summary>
        /// Time when user logged in
        /// </summary>
        public static DateTime LoginTime
        {
            get { return _loginTime; }
            set { _loginTime = value; }
        }

        /// <summary>
        /// Session timeout in minutes (from App.config)
        /// </summary>
        public static int SessionTimeoutMinutes
        {
            get
            {
                string configValue = ConfigurationManager.AppSettings["SessionTimeoutMinutes"];
                if (!string.IsNullOrEmpty(configValue) && int.TryParse(configValue, out int timeout))
                {
                    _sessionTimeoutMinutes = timeout;
                }
                return _sessionTimeoutMinutes;
            }
        }

        /// <summary>
        /// Checks if a user is currently logged in
        /// </summary>
        public static bool IsLoggedIn()
        {
            return _currentUser != null;
        }

        /// <summary>
        /// Checks if the current session is still valid
        /// </summary>
        public static bool IsSessionValid()
        {
            if (!IsLoggedIn()) return false;

            double minutesElapsed = (DateTime.Now - _loginTime).TotalMinutes;
            return minutesElapsed < SessionTimeoutMinutes;
        }

        /// <summary>
        /// Updates the last activity time to prevent session timeout
        /// </summary>
        public static void RefreshSession()
        {
            if (IsLoggedIn())
            {
                _loginTime = DateTime.Now;
            }
        }

        /// <summary>
        /// Logs out the current user and clears session data
        /// </summary>
        public static void Logout()
        {
            _currentUser = null;
            _loginTime = DateTime.MinValue;
        }

        /// <summary>
        /// Checks if the current user has a specific permission based on entity type
        /// </summary>
        public static bool HasPermission(string permission)
        {
            if (!IsLoggedIn()) return false;

            // Admin has all permissions
            if (_currentUser.EntityType == "ADMIN") return true;

            // Permission-based access control
            switch (permission.ToUpper())
            {
                case "ISSUE_TVR":
                    return _currentUser.EntityType == "LTO" || 
                           _currentUser.EntityType == "PNP" || 
                           _currentUser.EntityType == "LGU" || 
                           _currentUser.EntityType == "MMDA";

                case "MANAGE_IMPOUNDMENT":
                    return _currentUser.EntityType == "LTO" || 
                           _currentUser.EntityType == "TOWING";

                case "PROCESS_SETTLEMENT":
                    return _currentUser.EntityType == "LTO" || 
                           _currentUser.EntityType == "LGU";

                case "PROCESS_RETRIEVAL":
                    return _currentUser.EntityType == "LTO" || 
                           _currentUser.EntityType == "TOWING";

                case "SEND_NOTIFICATION":
                    return _currentUser.EntityType == "LTO";

                case "VIEW_REPORTS":
                    return true; // All entities can view reports

                case "MANAGE_USERS":
                    return _currentUser.EntityType == "ADMIN";

                case "LTFRB_OPERATIONS":
                    return _currentUser.EntityType == "LTFRB" || 
                           _currentUser.EntityType == "ADMIN";

                default:
                    return false;
            }
        }

        /// <summary>
        /// Gets the display name for the current user
        /// </summary>
        public static string GetCurrentUserDisplay()
        {
            if (!IsLoggedIn()) return "Not Logged In";
            return $"{_currentUser.FullName} ({_currentUser.EntityType})";
        }

        /// <summary>
        /// Gets the user ID of the current user
        /// </summary>
        public static int GetCurrentUserID()
        {
            if (!IsLoggedIn()) return 0;
            return _currentUser.UserID;
        }

        /// <summary>
        /// Gets the entity type of the current user
        /// </summary>
        public static string GetCurrentUserEntityType()
        {
            if (!IsLoggedIn()) return string.Empty;
            return _currentUser.EntityType;
        }

        /// <summary>
        /// Validates session and redirects to login if invalid
        /// </summary>
        public static bool ValidateSession()
        {
            if (!IsSessionValid())
            {
                Logout();
                return false;
            }

            RefreshSession();
            return true;
        }
    }
}
