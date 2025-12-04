using DotNetEnv;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenSeed_pboproject.Database {
    public class DbContext {
        public string connStr;

        public DbContext() {
            Env.Load();
            connStr = "Host=ep-empty-darkness-a1shlg0i-pooler.ap-southeast-1.aws.neon.tech; Database=neondb; Username=neondb_owner; Password=npg_3ihvaVerFz9K; SSL Mode=VerifyFull; Channel Binding=Require;";
        }
    }
}
