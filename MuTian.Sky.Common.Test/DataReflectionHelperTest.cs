using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Common.Test
{
    public class DataReflectionHelperTest
    {
        [Fact]
        public void ReflectFillingData_ObjTest()
        {

            User<int> user1 = new User<int>() { Id=1,Name="王五",Data=new List<int>() { 3} };
            User<int> user2 = new User<int>() { Id = 2, Name = "李四", Data = new List<int>() { 3,4 } };
            User<int> user3 = new User<int>() { Id = 3, Name = "赵六", Data = new List<int>() { 3 ,7} };
            user1.Users = new List<User<int>>() { user2, user3 };
            var user4 = DataReflectionHelper.ReflectFillingData_Obj<User<int>>(user1);

            Assert.True(user1.Name == user4.Name && user1.Id == user4.Id && user1.Users.Count == user4.Users.Count);
            Assert.True(user1.Name == user4.Name 
                && user1.Id == user4.Id 
                && user1.Users.Count == user4.Users.Count
                && user1.Data.Count == user4.Data.Count);
        }

        [Fact]
        public void ReflectFillingDataTest()
        {
            DataTable data = new DataTable();
            data.Columns.Add(new DataColumn("Id", typeof(int)));
            data.Columns.Add(new DataColumn("Name", typeof(string)));
            data.Rows.Add(new object[] { 1,"李四" });
            data.Rows.Add(new object[] { 2, "王五" });
            data.Rows.Add(new object[] { 3, "赵六" });
            List<User<int>> users = new List<User<int>>();
            foreach (DataRow item in data.Rows)
            {
                users.Add(DataReflectionHelper.ReflectFillingData<User<int>>(item, data));
            }
            Assert.Equal(3, users.Count);
        }
    }
}
