using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Serialization.Challenge_3__Classes {
    public class BankAccountService {


        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions {
            WriteIndented = true
        };

        // JSON Serialization
        static public string SerializeIntoJSON(BankAccount account) {

            string json = JsonSerializer.Serialize<BankAccount>(account, JsonOptions);
            return json;
        }

        static public BankAccount DeserializeFromJSON(string json) {

            BankAccount account = JsonSerializer.Deserialize<BankAccount>(json, JsonOptions);

            return account;
        }
    }
}
