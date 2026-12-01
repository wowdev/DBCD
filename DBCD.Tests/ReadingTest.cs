using DBCD.Providers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;

namespace DBCD.Tests
{
    [TestClass]
    public class ReadingTest
    {
        static GithubDBDProvider githubDBDProvider = new(true);
        static readonly WagoDBCProvider wagoDBCProvider = new();

        // Disabled as 7.1.0 definitions are not yet generally available
        /*
        [TestMethod]
        public void TestWDB5ReadingNoIndexData()
        {
            DBCD dbcd = new(wagoDBCProvider, githubDBDProvider);
            IDBCDStorage storage = dbcd.Load("Achievement_Category", "7.1.0.23222");
            var row = storage[1];
            Assert.AreEqual("Statistics", row["Name_lang"]);
        }
        */
        [TestMethod]
        public void TestWDB5Reading()
        {
            DBCD dbcd = new(wagoDBCProvider, githubDBDProvider);
            IDBCDStorage storage = dbcd.Load("Map", "7.1.0.23222");
            var row = storage[451];
            Assert.AreEqual("development", row["Directory"]);
        }

        [TestMethod]
        public void TestWDC1Reading()
        {
            DBCD dbcd = new(wagoDBCProvider, githubDBDProvider);
            IDBCDStorage storage = dbcd.Load("Map", "7.3.5.25600");

            var row = storage[451];
            Assert.AreEqual("development", row["Directory"]);
        }

        [TestMethod]
        public void TestWDC2Reading()
        {
            DBCD dbcd = new(wagoDBCProvider, githubDBDProvider);
            IDBCDStorage storage = dbcd.Load("Map", "8.0.1.26231");

            var row = storage[451];
            Assert.AreEqual("development", row["Directory"]);
        }

        [TestMethod]
        public void TestWDC3Reading()
        {
            DBCD dbcd = new(wagoDBCProvider, githubDBDProvider);
            IDBCDStorage storage = dbcd.Load("Map", "9.2.7.45745");

            var row = storage[451];
            Assert.AreEqual("development", row["Directory"]);
        }

        [TestMethod]
        public void TestWDC4Reading()
        {
            DBCD dbcd = new(wagoDBCProvider, githubDBDProvider);
            IDBCDStorage storage = dbcd.Load("Map", "10.1.0.48480");

            var row = storage[2574];
            Assert.AreEqual("Dragon Isles", row["MapName_lang"]);
        }

        [TestMethod]
        public void TestWDC5Reading()
        {
            DBCD dbcd = new(wagoDBCProvider, githubDBDProvider);
            IDBCDStorage storage = dbcd.Load("Map", "10.2.5.52432");

            var row = storage[2574];
            Assert.AreEqual("Dragon Isles", row["MapName_lang"]);
        }

        [TestMethod]
        public void TestWDC5ReadingBDBDNoCache()
        {
            DBCD dbcd = new(wagoDBCProvider, GithubBDBDProvider.GetStream(true));
            IDBCDStorage storage = dbcd.Load("Map", "10.2.5.52432");

            var row = storage[2574];
            Assert.AreEqual("Dragon Isles", row["MapName_lang"]);
        }

        [TestMethod]
        public void TestSparseReading()
        {
            DBCD dbcd = new(wagoDBCProvider, githubDBDProvider);
            IDBCDStorage storage = dbcd.Load("ItemSparse", "9.2.7.45745");

            var row = storage[132172];
            Assert.AreEqual("Crowbar", row["Display_lang"]);
        }

        [TestMethod]
        [DataRow("WDB3")]
        [DataRow("WDB4")]
        public void TestInlineIdReadingWithoutIndexData(string format)
        {
            var dir = Path.Combine(Path.GetTempPath(), "DBCD.Tests", Guid.NewGuid().ToString());
            Directory.CreateDirectory(dir);

            try
            {
                File.WriteAllText(Path.Combine(dir, "Mini.dbd"), "COLUMNS\nint ID\nint Level\n\nBUILD 7.0.1.20740\n$id$ID<32>\nLevel<32>\n");

                using (var writer = new BinaryWriter(File.Create(Path.Combine(dir, "Mini.db2"))))
                {
                    writer.Write(System.Text.Encoding.ASCII.GetBytes(format));
                    writer.Write(2);        // record count
                    writer.Write(2);        // field count
                    writer.Write(8);        // record size
                    writer.Write(1);        // string table size
                    writer.Write(0u);       // table hash
                    writer.Write(20740u);   // build
                    writer.Write(0u);       // timestamp
                    writer.Write(1);        // min id
                    writer.Write(3);        // max id
                    writer.Write(0);        // locale
                    writer.Write(8);        // copy table size
                    if (format == "WDB4")
                        writer.Write(0u);   // flags
                    writer.Write(1); writer.Write(100);
                    writer.Write(2); writer.Write(200);
                    writer.Write((byte)0);  // string table
                    writer.Write(3); writer.Write(1); // copy table: row 3 is a copy of row 1
                }

                DBCD dbcd = new(new FilesystemDBCProvider(dir), new FilesystemDBDProvider(dir));
                IDBCDStorage storage = dbcd.Load("Mini", "7.0.1.20740");

                Assert.AreEqual(3, storage.Count);
                Assert.AreEqual(1, storage[1]["ID"]);
                Assert.AreEqual(100, storage[1]["Level"]);
                Assert.AreEqual(2, storage[2]["ID"]);
                Assert.AreEqual(200, storage[2]["Level"]);
                Assert.AreEqual(3, storage[3]["ID"]);
                Assert.AreEqual(100, storage[3]["Level"]);
            }
            finally
            {
                Directory.Delete(dir, true);
            }
        }

        [TestMethod]
        public void TestNonInlineRelation()
        {
            DBCD dbcd = new(wagoDBCProvider, githubDBDProvider);
            IDBCDStorage storage = dbcd.Load("MapDifficulty", "9.2.7.45745");

            var row = storage[38];
            Assert.AreEqual(451, row["MapID"]);
        }

        [TestMethod]
        public void TestEncryptedInfo()
        {
            DBCD dbcd = new DBCD(wagoDBCProvider, githubDBDProvider);

            var storage = dbcd.Load("SpellName", "11.0.2.55959");

            foreach (var section in storage.GetEncryptedSections())
            {
                Console.WriteLine($"Found encrypted section encrypted with key {section.Key} containing {section.Value} rows");
            }
        }

        [TestMethod]
        public void TestGithubDBDProviderNoCache()
        {
            var noCacheProvider = new GithubDBDProvider(false);
            noCacheProvider.StreamForTableName("ItemSparse");
        }

        [TestMethod]
        public void TestGithubDBDProviderWithCache()
        {
            githubDBDProvider.StreamForTableName("ItemSparse");
        }

        [TestMethod]
        public void TestReadingAllDB2s()
        {
            return; // Only run this test manually
            var localDBDProvider = new FilesystemDBDProvider("D:\\Projects\\WoWDBDefs\\definitions");

            //var build = "3.3.5.12340"; // WDBC
            //var build = "6.0.1.18179"; // WDB2
            //var build = "7.0.1.20740"; // WDB3, only 1 DBD sadly
            //var build = "7.0.1.20810"; // WDB4, only 2 DBDs sadly
            //var build = "7.2.0.23436"; // WDB5, only Map.db2
            //var build = "7.3.5.25928"; // WDB6
            //var build = "7.3.5.25928"; // WDC1
            //var build = "8.0.1.26231"; // WDC2
            //var build = "9.1.0.39653"; // WDC3
            //var build = "10.1.0.48480"; // WDC4
            var build = "11.0.2.56044"; // WDC5

            var localDBCProvider = new FilesystemDBCProvider(Path.Combine("DBCCache", build));
            var dbcd = new DBCD(localDBCProvider, localDBDProvider);
            var allDB2s = wagoDBCProvider.GetAllTableNames();

            var attemptedTables = 0;
            var successfulTables = 0;

            foreach (var tableName in allDB2s)
            {
                // I think this table is meant to crash the test, so we skip it
                if (tableName == "UnitTestSparse")
                    continue;

                if (!localDBDProvider.ContainsBuild(tableName, build))
                    continue;

                attemptedTables++;

                try
                {
                    var storage = dbcd.Load(tableName, build);
                    successfulTables++;
                }
                catch (FileNotFoundException e)
                {
                    Console.WriteLine($"Failed to load {tableName} for build {build}, does not exist in build.");
                    successfulTables++; // this counts
                }
                catch (Exception e)
                {
                    Console.WriteLine("Failed to load " + tableName + " for build " + build + ": " + e.Message + "\n" + e.StackTrace);
                }
            }

            Assert.AreEqual(attemptedTables, successfulTables);
        }

        //[TestMethod]
        //public void TestHotfixApplying()
        //{
        //    DBCD dbcd = new DBCD(dbcProvider, githubDBDProvider);

        //    var storage = dbcd.Load("ItemSparse");
        //    var hotfix = new HotfixReader("hotfix.bin");

        //    var countBefore = storage.Count;
        //    storage = storage.ApplyingHotfixes(hotfix);

        //    var countAfter = storage.Count;

        //    System.Console.WriteLine($"B: {countBefore} => A: {countAfter}");
        //}

        //[TestMethod]
        //public void TestFilesystemDBDProvider()
        //{
        //    DBCD dbcd = new DBCD(dbcProvider, dbdProvider);
        //    var storage = dbcd.Load("SpellName", locale: Locale.EnUS);
        //    // Spell is present in Classic Era -> Retail: https://www.wowhead.com/spell=17/
        //    Assert.AreEqual("Power Word: Shield", storage[17]["Name_lang"]);
        //}

        [TestMethod]
        public void TestEnumReadingSingle()
        {
            var dbcd = new DBCD(wagoDBCProvider, githubDBDProvider, new GithubEnumProvider(useCache: true));

            var storage = dbcd.Load("SpellEffect", "12.0.1.66220");
            var spellEffectRow = storage[1177101];
            Assert.AreEqual(spellEffectRow.IsEnumMember("Effect", "SET_PLAYER_DATA_ELEMENT_ACCOUNT"), true);
        }

        [TestMethod]
        public void TestEnumReadingArray()
        {
            var dbcd = new DBCD(wagoDBCProvider, githubDBDProvider, new GithubEnumProvider(useCache: true));

            var storage = dbcd.Load("SpellMisc", "12.0.1.66220");
            var spellMiscRow = storage[66253];

            Assert.AreEqual(spellMiscRow.HasFlag("Attributes", 0, "ON_NEXT_SWING"), false);
            Assert.AreEqual(spellMiscRow.HasFlag("Attributes", 0, "HIDDEN_CLIENTSIDE"), true);

            // Throws an exception because the Enum Member is not in the Enum
            Assert.Throws<KeyNotFoundException>(() => spellMiscRow.HasFlag("Attributes", 1, "HIDDEN_CLIENTSIDE"));
        }

        [TestMethod]
        public void TestPalletReadingOrder()
        {
            DBCD dbcd = new(wagoDBCProvider, githubDBDProvider);
            IDBCDStorage storage = dbcd.Load("PlayerCondition", "12.1.5.69848");

            // These surrounding columns have incorrect values if pallet reading is in the wrong order
            var row = storage[52534];
            Assert.AreEqual((sbyte)0, row["MinPVPRank"]);
            Assert.AreEqual((sbyte)0, row["MaxPVPRank"]);
            Assert.AreEqual(0, row["ContentTuningID"]);
        }
    }
}
