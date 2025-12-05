using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Firebase;
using Firebase.Database;
using Firebase.Database.Query;

namespace Unique_App
{
    public class FirebaseHelper
    {
        FirebaseClient firebase = new FirebaseClient("https://unique-c1328-default-rtdb.firebaseio.com/");

        public async Task AddRecord(string dt, string w, string br, string bs)
        {
            await firebase
                .Child("UniquRecord")
                .PostAsync(new UniquRecord() { Stdate = dt, Sttime = w, SDate = br,EDate = bs });
        }

        public async Task<List<UniquRecord>> GetAllUniquRecord()
        {
            return (await firebase
                .Child("UniquRecord")
                .OnceAsync<UniquRecord>()).Select(item => new UniquRecord
                {
                    Stdate = item.Object.Stdate,
                    Sttime = item.Object.Sttime,
                    SDate = item.Object.SDate,
                    EDate = item.Object.EDate
                }).ToList();
        }

    }

}
