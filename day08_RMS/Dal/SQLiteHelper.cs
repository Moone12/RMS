using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    //封装增删改查
    public class SQLiteHelper
    {
        //数据库连接字符串
        private readonly string _connStr = "DataSource = RMS0701.db";
        private SQLiteConnection _sqliteConnection;
        private SQLiteTransaction _sQLiteTransaction;

        public SQLiteHelper()
        {
            _sqliteConnection = new SQLiteConnection(_connStr);
            _sqliteConnection.Open();
        }

        public void BeginTransaction()
        {
            _sQLiteTransaction = _sqliteConnection.BeginTransaction();
        }

        public SQLiteDataReader ExecuteReader(string sql,params SQLiteParameter[] sQLiteParameters)
        {
            using (SQLiteCommand sQLiteCommand = new SQLiteCommand(sql, _sqliteConnection))
            {
                if (_sQLiteTransaction != null)
                {
                    sQLiteCommand.Transaction = _sQLiteTransaction;
                }
                sQLiteCommand.Parameters.AddRange(sQLiteParameters);

                return sQLiteCommand.ExecuteReader();
            }
        }

        public int ExecuteNonQuery(string sql, params SQLiteParameter[] sQLiteParameters)
        {
            using (SQLiteCommand sQLiteCommand = new SQLiteCommand(sql, _sqliteConnection))
            {
                if (_sQLiteTransaction != null)
                {
                    sQLiteCommand.Transaction = _sQLiteTransaction;
                }
                sQLiteCommand.Parameters.AddRange(sQLiteParameters);

                return sQLiteCommand.ExecuteNonQuery();
            }
        }

        public object ExecuteScalar(string sql, params SQLiteParameter[] sQLiteParameters)
        {
            using (SQLiteCommand sQLiteCommand = new SQLiteCommand(sql, _sqliteConnection))
            {
                if (_sQLiteTransaction != null)
                {
                    sQLiteCommand.Transaction = _sQLiteTransaction;
                }
                sQLiteCommand.Parameters.AddRange(sQLiteParameters);

                return sQLiteCommand.ExecuteScalar();
            }
        }

        public DataTable FillDataTable(string sql, params SQLiteParameter[] sQLiteParameters)
        {
            DataTable dt = new DataTable();
            using (SQLiteDataAdapter sQLiteDataAdapter = new SQLiteDataAdapter(sql, _sqliteConnection))
            {
                SQLiteCommand selectCommand = sQLiteDataAdapter.SelectCommand;
                if (_sQLiteTransaction != null)
                {
                    selectCommand.Transaction = _sQLiteTransaction;
                }
                selectCommand.Parameters.AddRange(sQLiteParameters);
                sQLiteDataAdapter.Fill(dt);
                return dt;
            }
        }

        public void Commit()
        {
            if (_sQLiteTransaction != null)
            {
                _sQLiteTransaction.Commit();
                Close();
            }
        }
        public void Rollback()
        {
            if (_sQLiteTransaction != null)
            {
                _sQLiteTransaction.Rollback();
                Close();
            }
        }
        public void Close()
        {
            _sqliteConnection.Close();
        }
    }
}
