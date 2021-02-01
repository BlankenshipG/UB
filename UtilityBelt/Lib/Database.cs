using LiteDB;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Models;

namespace UtilityBelt.Lib {
    public class Database : IDisposable {
        internal LiteDatabase ldb;
        private LiteCollection<Landblock> landblocks;
        private bool didInitRetry = false;
        internal LiteCollection<Landblock> Landblocks {
            get {
                if (landblocks == null)
                    Init();
                return landblocks;
            }
        }
        private LiteCollection<Weenie> weenies;
        internal LiteCollection<Weenie> Weenies {
            get {
                if (weenies == null)
                    Init();
                return weenies;
            }
        }
        private LiteCollection<PersistentVariable> persistentVariables;
        internal LiteCollection<PersistentVariable> PersistentVariables {
            get {
                if (persistentVariables == null)
                    Init();
                return persistentVariables;
            }
        }
        private LiteCollection<GlobalVariable> globalVariables;
        internal LiteCollection<GlobalVariable> GlobalVariables {
            get {
                if (globalVariables == null)
                    Init();
                return globalVariables;
            }
        }
        private LiteCollection<QuestFlag> questFlags;
        internal LiteCollection<QuestFlag> QuestFlags {
            get {
                if (questFlags == null)
                    Init();
                return questFlags;
            }
        }
        private LiteCollection<Character> characters;
        internal LiteCollection<Character> Characters {
            get {
                if (characters == null)
                    Init();
                return characters;
            }
        }
        public static string DBPath { get; private set; }

        private Character character;
        internal Character Character {
            get {
                return character;
            }
        }

        public Database(string dbPath) {
            DBPath = dbPath;
        }

        internal void Init() {
            try {
                if (ldb != null)
                    ldb.Dispose();

                ldb = new LiteDatabase(DBPath);
                weenies = ldb.GetCollection<Weenie>("weenies");
                landblocks = ldb.GetCollection<Landblock>("landblocks");
                persistentVariables = ldb.GetCollection<PersistentVariable>("persistent_variables");
                globalVariables = ldb.GetCollection<GlobalVariable>("global_variables");
                questFlags = ldb.GetCollection<QuestFlag>("quest_flags");
                characters = ldb.GetCollection<Character>("characters");

                persistentVariables.EnsureIndex("Server");
                persistentVariables.EnsureIndex("Character");
                persistentVariables.EnsureIndex("Name");

                globalVariables.EnsureIndex("Server");
                globalVariables.EnsureIndex("Name");

                questFlags.EnsureIndex("Server");
                questFlags.EnsureIndex("Character");
                questFlags.EnsureIndex("Key");

                character = characters.FindOne(Query.And(
                    Query.EQ("CharacterId", UBHelper.Core.LoginCharacterID),
                    Query.EQ("WorldName", UBHelper.Core.WorldName)
                ));
                if (character == null) {
                    character = new Character() {
                        CharacterId = UBHelper.Core.LoginCharacterID,
                        WorldName = UBHelper.Core.WorldName,
                        LastUpdated = DateTime.UtcNow
                    };
                    Characters.Insert(character);
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                if (!didInitRetry) {
                    if (!(ex is System.IO.IOException)) {
                        Logger.LogException($"Deleting corrupt database file: {DBPath}");
                        try {
                            File.Move(DBPath, $"{DBPath}.corruptBackup");
                        }
                        catch (Exception innerEx) {
                            Logger.LogException(innerEx);
                        }
                    }
                    didInitRetry = true;
                    Init();
                }
            }
        }

        internal void UpdateCharacter() {
            Character.LastUpdated = DateTime.UtcNow;
            Characters.Update(Character);
        }

        #region IDisposable Support
        private bool disposedValue = false; // To detect redundant calls

        protected virtual void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    if (ldb != null) {
                        ldb.Dispose();
                    }
                }
                disposedValue = true;
            }
        }
        public void Dispose() {
            Dispose(true);
        }

        internal void Shrink() {
            Init();
            ldb.Shrink();
        }
        #endregion
    }
}
