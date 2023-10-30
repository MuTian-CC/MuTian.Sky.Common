using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Common.Test
{
    public class DirectoryHelperTest
    {
        [Fact]
        public void GetRuntimeDirectoryTest() {
            var path = DirectoryHelper.GetRuntimeDirectory("F:/dd/aaa/cc/t.txt");
            //win
            Assert.Equal("F:\\dd\\aaa\\cc\\t.txt", path);
            //linux
            //Assert.Equal("F:/dd/aaa/cc/t.txt", path);
        }
    }
}
