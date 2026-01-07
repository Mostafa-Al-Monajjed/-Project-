using C_AdvancePROJECT.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace C_AdvancePROJECT.services
{
    public class UserManagementService
    {
        // قائمة جميع المستخدمين
        private List<user> _users;

        // المنشئ
        public UserManagementService() { }
        

        // الحصول على جميع المستخدمين
        public List<user> GetAllUsers() => Users;

        // البحث عن مستخدم بواسطة المعرف
        public User GetUserById(int id) =>
            _users.FirstOrDefault(u => u.Id == id);

        // البحث عن مستخدم بواسطة اسم المستخدم
        public User GetUserByUsername(string username) =>
            _users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

        // إضافة مستخدم جديد
        public void AddUser(string fullName, string username, string password,
                           string role, bool isActive = true)
        {
            // التأكد من عدم تكرار اسم المستخدم
            if (_users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException("اسم المستخدم موجود مسبقاً");

            // إنشاء المستخدم حسب الدور
            User newUser;
            int nextId = _users.Count > 0 ? _users.Max(u => u.Id) + 1 : 1;

            switch (role.ToLower())
            {
                case "admin":
                    newUser = new Admin(nextId, fullName, username, password);
                    break;
                case "systemmanager":
                    newUser = new SystemManager(nextId, fullName, username, password);
                    break;
                case "cashier":
                    newUser = new Cashier(nextId, fullName, username, password);
                    break;
                default:
                    throw new ArgumentException("الدور غير صحيح");
            }

            newUser.IsActive = isActive;
            _users.Add(newUser);
            SaveData();
        }

        // تحديث بيانات المستخدم
        public void UpdateUser(int id, string fullName, string username,
                              string role, bool isActive)
        {
            var user = GetUserById(id);
            if (user != null)
            {
                // التحقق من أن اسم المستخدم الجديد غير مستخدم من قبل مستخدم آخر
                if (_users.Any(u => u.Id != id && u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
                    throw new ArgumentException("اسم المستخدم موجود مسبقاً");

                user.FullName = fullName;
                user.Username = username;
                user.IsActive = isActive;

                // يمكن تغيير الدور
                if (user.GetRole() != role)
                {
                    // حذف وإضافة من جديد بنفس المعرف
                    _users.Remove(user);

                    User updatedUser;
                    switch (role.ToLower())
                    {
                        case "admin":
                            updatedUser = new Admin(id, fullName, username, user.Password);
                            break;
                        case "systemmanager":
                            updatedUser = new SystemManager(id, fullName, username, user.Password);
                            break;
                        case "cashier":
                            updatedUser = new Cashier(id, fullName, username, user.Password);
                            break;
                        default:
                            throw new ArgumentException("the role is wronge");
                    }

                    updatedUser.IsActive = isActive;
                    _users.Add(updatedUser);
                }

                SaveData();
            }
        }

        // تغيير كلمة المرور
        public void ChangePassword(int userId, string newPassword)
        {
            var user = GetUserById(userId);
            if (user != null)
            {
                user.Password = newPassword;
                SaveData();
            }
        }

        // تفعيل/تعطيل حساب المستخدم
        public void ToggleUserStatus(int userId)
        {
            var user = GetUserById(userId);
            if (user != null)
            {
                user.IsActive = !user.IsActive;
                SaveData();
            }
        }

        // حذف مستخدم
        public void DeleteUser(int userId)
        {
            var user = GetUserById(userId);
            if (user != null)
            {
                _users.Remove(user);
                SaveData();
            }
        }

        // حفظ البيانات
        private void SaveData()
        {
            FileManager.SaveUsers(_users);
        }
    }
}
