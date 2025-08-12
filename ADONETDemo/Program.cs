using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Data.SqlClient;

namespace ADONETDemo
{
    class Program
    {
        #region 基本CRUD操作

        //static void Main(string[] args)
        //{
        //    //【1】数据库连接字符串和连接对象
        //    string connString = "Server=.;DataBase=StudentManageDB;uid=sa;Pwd=password01!";
        //    SqlConnection conn = new SqlConnection(connString);
        //    //【2】数据库的操作对象
        //    string sql = "insert into StudentClass(ClassId,ClassName) values({0},'{1}')";
        //    sql = string.Format(sql, 8, "软件实训2班");
        //    SqlCommand cmd = new SqlCommand(sql, conn);
        //    //【3】打开连接执行操作
        //    conn.Open();
        //    int result = cmd.ExecuteNonQuery();//返回的是受影响的行数
        //    //【4】关闭连接
        //    conn.Close();
        //    Console.WriteLine(result.ToString());

        //    Console.Read();
        //}
        //static void Main(string[] args)
        //{
        //    //【1】数据库连接字符串和连接对象
        //    string connString = "Server=.;DataBase=StudentManageDB;uid=sa;Pwd=password01!";
        //    SqlConnection conn = new SqlConnection(connString);
        //    //【2】数据库的操作对象
        //    string sql = "update StudentClass set  ClassName='{0}' where ClassId={1}";
        //    sql = string.Format(sql, "软件实训1班", 7);
        //    SqlCommand cmd = new SqlCommand(sql, conn);
        //    //【3】打开连接执行操作
        //    conn.Open();
        //    int result = cmd.ExecuteNonQuery();//返回的是受影响的行数
        //    //【4】关闭连接
        //    conn.Close();
        //    Console.WriteLine(result.ToString());

        //    Console.Read();

        //}

        //static void Main(string[] args)
        //{
        //    //【1】数据库连接字符串和连接对象
        //    string connString = "Server=.;DataBase=StudentManageDB;uid=sa;Pwd=password01!";
        //    SqlConnection conn = new SqlConnection(connString);
        //    //【2】数据库的操作对象
        //    string sql = "delete from StudentClass where ClassId={0}";
        //    sql = string.Format(sql, 8);
        //    SqlCommand cmd = new SqlCommand(sql, conn);
        //    //【3】打开连接执行操作
        //    conn.Open();
        //    int result = cmd.ExecuteNonQuery();//返回的是受影响的行数
        //    //【4】关闭连接
        //    conn.Close();
        //    Console.WriteLine(result.ToString());

        //    Console.Read();

        //}

        //返回单一结果的查询
        //static void Main(string[] args)
        //{
        //    //【1】数据库连接字符串和连接对象
        //    string connString = "Server=.;DataBase=StudentManageDB;uid=sa;Pwd=password01!";
        //    SqlConnection conn = new SqlConnection(connString);
        //    //【2】数据库的操作对象
        //    string sql = "select ClassName from StudentClass where ClassId={0}";
        //    sql = string.Format(sql, 7);
        //    SqlCommand cmd = new SqlCommand(sql, conn);
        //    //【3】打开连接执行查询
        //    conn.Open();
        //    object result = cmd.ExecuteScalar();//返回的是单行单列
        //    //【4】关闭连接
        //    conn.Close();
        //    Console.WriteLine(result.ToString());

        //    Console.Read();

        //}

        //返回一个结果集的查询
        //static void Main(string[] args)
        //{
        //    //【1】数据库连接字符串和连接对象
        //    string connString = "Server=.;DataBase=StudentManageDB;uid=sa;Pwd=password01!";
        //    SqlConnection conn = new SqlConnection(connString);
        //    //【2】数据库的操作对象
        //    string sql = "select ClassName,ClassId from StudentClass";
        //    SqlCommand cmd = new SqlCommand(sql, conn);
        //    //【3】打开连接执行查询
        //    conn.Open();
        //    SqlDataReader objReader = cmd.ExecuteReader();//返回一个结果集对象（并没有返回数据）
        //    //【5】在线读取数据(读取数据的时候，必须保证连接是成功的，不能关闭)
        //    while (objReader .Read())
        //    {
        //        Console.WriteLine("{0}\t{1}",objReader["ClassId"].ToString (),objReader["ClassName"]);
        //    }
        //    //【5】关闭读取器和数据库连接
        //    objReader.Close();
        //    conn.Close();

        //    Console.Read();

        //}

        #endregion

        #region 基于通用数据访问类的CRUD

        //static void Main(string[] args)
        //{           
           string sql = "insert into StudentClass(ClassId,ClassName) values({0},'{1}')";
        //    sql = string.Format(sql, 8, "软件实训2班");
        //    int result = SQLHelper.Update(sql);

        //    Console.WriteLine(result.ToString());
        //    Console.Read();
        //}

        //static void Main(string[] args)
        //{         
        //    string sql = "update StudentClass set  ClassName='{0}' where ClassId={1}";
        //    sql = string.Format(sql, "软件实训100班", 7);
        //    int result = SQLHelper.Update(sql);
        //    Console.WriteLine(result.ToString());

        //    Console.Read();

        //}

        //static void Main(string[] args)
        //{
        //    string sql = "delete from StudentClass where ClassId={0}";
        //    sql = string.Format(sql, 8);
        //    int result = SQLHelper.Update(sql);
        //    Console.WriteLine(result.ToString());

        //    Console.Read();
        //}

        // 返回单一结果的查询
        //static void Main(string[] args)
        //{

        //    string sql = "select ClassName from StudentClass where ClassId={0}";
        //    sql = string.Format(sql, 7);
        //    object result = SQLHelper.GetSingleResult(sql);

        //    Console.WriteLine(result.ToString());

        //    Console.Read();

        //}

        //返回一个结果集的查询
        //static void Main(string[] args)
        //{
        //    string sql = "select ClassName,ClassId from StudentClass";

        //    SqlDataReader objReader = SQLHelper.GetReader(sql);

        //    while (objReader.Read())
        //    {
        //        Console.WriteLine("{0}\t{1}", objReader["ClassId"].ToString(), objReader["ClassName"]);
        //    }
        //    //关闭读取器并自动关闭连接
        //    objReader.Close();

        //    Console.Read();
        //}

        #endregion

        #region 基于通用数据访问类的CRUD（使用带参数的SQL语句）

        //static void Main(string[] args)
        //{
        //    //【1】数据库连接字符串和连接对象
        //    string connString = "Server=.;DataBase=StudentManageDB;uid=sa;Pwd=password01!";
        //    SqlConnection conn = new SqlConnection(connString);
        //    //定义带参数SQL语句
        //    string sql = "insert into StudentClass(ClassId,ClassName) values(@ClassId,@ClassName)";
        //    //封装参数数据
        //    SqlParameter[] param = new SqlParameter[]
        //    {
        //        new SqlParameter("@ClassId",8),
        //        new SqlParameter("@ClassName","软件实训2班")
        //    };
        //    SqlCommand cmd = new SqlCommand(sql, conn);
        //    cmd.Parameters.AddRange(param);

        //    //【3】打开连接执行操作
        //    conn.Open();
        //    int result = cmd.ExecuteNonQuery();//返回的是受影响的行数
        //    //【4】关闭连接
        //    conn.Close();
        //    Console.WriteLine(result.ToString());

        //    Console.Read();
        //}
        static void Main(string[] args)
        {
            //string sql = "insert into StudentClass(ClassId,ClassName) values({0},'{1}')";
            //sql = string.Format(sql, 8, "软件实训2班");

            //【1】定义带参数SQL语句
            string sql = "insert into StudentClass(ClassId,ClassName) values(@ClassId,@ClassName)";
            //【2】封装参数数据
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@ClassId",9),
                new SqlParameter("@ClassName","软件实训3班")
            };

            int result = SQLHelper.Update(sql, param);

            Console.WriteLine(result.ToString());
            Console.Read();
        }

        //static void Main(string[] args)
        //{         
        //    string sql = "update StudentClass set  ClassName='{0}' where ClassId={1}";
        //    sql = string.Format(sql, "软件实训100班", 7);
        //    int result = SQLHelper.Update(sql);
        //    Console.WriteLine(result.ToString());

        //    Console.Read();

        //}

        //static void Main(string[] args)
        //{
        //    string sql = "delete from StudentClass where ClassId={0}";
        //    sql = string.Format(sql, 8);
        //    int result = SQLHelper.Update(sql);
        //    Console.WriteLine(result.ToString());

        //    Console.Read();
        //}

        // 返回单一结果的查询
        //static void Main(string[] args)
        //{

        //    string sql = "select ClassName from StudentClass where ClassId={0}";
        //    sql = string.Format(sql, 7);
        //    object result = SQLHelper.GetSingleResult(sql);

        //    Console.WriteLine(result.ToString());

        //    Console.Read();

        //}

        //返回一个结果集的查询
        //static void Main(string[] args)
        //{
        //    string sql = "select ClassName,ClassId from StudentClass";

        //    SqlDataReader objReader = SQLHelper.GetReader(sql);

        //    while (objReader.Read())
        //    {
        //        Console.WriteLine("{0}\t{1}", objReader["ClassId"].ToString(), objReader["ClassName"]);
        //    }
        //    //关闭读取器并自动关闭连接
        //    objReader.Close();

        //    Console.Read();
        //}

        #endregion
    }
}
