using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Data.SqlClient;

namespace ADONETDemo
{
    /// <summary>
    /// 通用数据访问类（如果不是大项目，单独成为一个模块，该类不需要使用public）
    /// 为了提高访问的效率，以下方法我们采用static
    /// </summary>
    class SQLHelper
    {
        //定义数据库连接字符串
        private static string connString = "Server=.;DataBase=StudentManageDB;uid=sa;Pwd=password01!";
        /// <summary>
        /// 执行增删改操作
        /// </summary>
        /// <param name="sql">SQL语句</param>
        /// <returns>返回受影响的行数</returns>
        public static int Update(string sql)
        {
            SqlConnection conn = new SqlConnection(connString);
            SqlCommand cmd = new SqlCommand(sql, conn);
            try
            {
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                //在这个地方写入日志...
                string errorInfo = "执行public static int Update(string sql)方法时发生异常：" + ex.Message;
                throw new Exception(errorInfo);
            }
            finally
            {
                conn.Close();
            }
        }
        public static int Update(string sql, SqlParameter[] param)
        {
            SqlConnection conn = new SqlConnection(connString);
            SqlCommand cmd = new SqlCommand(sql, conn);
            if (param != null)//判断是否有参数
                cmd.Parameters.AddRange(param);
            try
            {
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                //在这个地方写入日志...
                string errorInfo = "执行public static int Update(string sql)方法时发生异常：" + ex.Message;
                throw new Exception(errorInfo);
            }
            finally
            {
                conn.Close();
            }
        }
        /// <summary>
        /// 执行返回单一结果的查询
        /// </summary>
        /// <param name="sql"></param>
        /// <returns>返回单行单列的数据</returns>
        public static object GetSingleResult(string sql)
        {
            SqlConnection conn = new SqlConnection(connString);
            SqlCommand cmd = new SqlCommand(sql, conn);
            try
            {
                conn.Open();
                return cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                //在这个地方写入日志...
                string errorInfo = "执行public static int GetSingleResult(string sql)方法时发生异常：" + ex.Message;
                throw new Exception(errorInfo);
            }
            finally
            {
                conn.Close();
            }
        }
        /// <summary>
        /// 返回一个结果集的查询
        /// </summary>
        /// <param name="sql"></param>
        /// <returns>返回一个结果集</returns>
        public static SqlDataReader GetReader(string sql)
        {
            SqlConnection conn = new SqlConnection(connString);
            SqlCommand cmd = new SqlCommand(sql, conn);
            try
            {
                conn.Open();
                return cmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                //在这个地方写入日志...
                string errorInfo = "执行public static int GetSingleResult(string sql)方法时发生异常：" + ex.Message;
                throw new Exception(errorInfo);
            }
            //finally
            //{
            //    conn.Close();
            //}
        }
    }
}
