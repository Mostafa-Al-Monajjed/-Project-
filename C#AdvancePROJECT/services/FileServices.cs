using C_AdvancePROJECT.Exciption;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace C_AdvancePROJECT.services
{

    public class FileService<T> where T : class
    {
        private readonly string FilePath;
        private readonly JsonSerializerOptions _jsonOptions;

        public FileService(string fileName)
        {
            FilePath = Path.Combine("Data", fileName);
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            EnsureDirectoryExists();
        }

        private void EnsureDirectoryExists()
        {
            var directory = Path.GetDirectoryName(FilePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory!);
            }

            if (!File.Exists(FilePath))
            {
                File.WriteAllText(FilePath, "[]");
            }
        }

        public List<T> LoadData()
        {
            try
            {
                if (!File.Exists(FilePath))
                    return new List<T>();

                var json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<List<T>>(json, _jsonOptions) ?? new List<T>();
            }
            catch (Exception ex)
            {
                throw new FileOperationException($"فشل في قراءة الملف: {FilePath}", ex);
            }
        }

        public void SaveData(List<T> data)
        {
            try
            {
                var json = JsonSerializer.Serialize(data, _jsonOptions);
                File.WriteAllText(FilePath, json);
            }
            catch (Exception ex)
            {
                throw new FileOperationException($"فشل في حفظ الملف: {FilePath}", ex);
            }
        }

        public void AddItem(T item)
        {
            var data = LoadData();
            data.Add(item);
            SaveData(data);
        }

        public void UpdateItem(Func<T, bool> predicate, Action<T> updateAction)
        {
            var data = LoadData();
            var item = data.FirstOrDefault(predicate);

            if (item != null)
            {
                updateAction(item);
                SaveData(data);
            }
        }

        public void DeleteItem(Func<T, bool> predicate)
        {
            var data = LoadData();
            data.RemoveAll(p => predicate(p));
            SaveData(data);
        }
    }
}
