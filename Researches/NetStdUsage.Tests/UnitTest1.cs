namespace NetStdUsage.Tests;

public sealed class ArrayPoolUsageTests
{
    [Fact]
    public void ArrayPoolDefaultBehaviourWithFixedSize()
    {
        var fixedSize = 10;
        var arrPool = ArrayPoolUsage<int>.Create();
        
        List<int[]> rentedArrs = new List<int[]>
        {
            arrPool.Rent(fixedSize),
            arrPool.Rent(fixedSize),
            arrPool.Rent(fixedSize),
            arrPool.Rent(fixedSize),
            arrPool.Rent(fixedSize),
        };
        
        foreach (var ra in rentedArrs)
        {
            for (int i = 0; i < fixedSize; i++)
            {
                ra[i] = i * 2;
            }
        }

        foreach (var ra in rentedArrs)
        {
            arrPool.Return(ra);
        }

        for (int i = 0; i < rentedArrs.Count; i++)
        {
            var rentAgain = arrPool.Rent(fixedSize);
            
            //Assert.Contains(rentAgain, rentedArrs); // проверяет элементы массива, а нам важна уникальность ссылки.
            
            var existed = rentedArrs.FirstOrDefault(ra => ra.GetHashCode() == rentAgain.GetHashCode());
            Assert.NotNull(existed);
            
            // ВАЖНО ИСПОЛЬЗОВАТЬ фиксированный размер, указанный изначально, пул может вернуть размер больше, minSize а не FIXED SIZE.
            for (int j = 0; j < fixedSize; j++)
            {
                Assert.Equal(j * 2, existed[j]);
            }
        }
    }
    
    [Fact]
    public void ArrayPoolDefaultBehaviourWithDifferentSizes()
    {
        var sizes = new int[]
        {
            10,
            200,
            50
        };
        
        var arrPool = ArrayPoolUsage<int>.Create();

        foreach (var sz in sizes)
        {
            List<int[]> rentedArrs = new List<int[]>
            {
                arrPool.Rent(sz),
                arrPool.Rent(sz),
                arrPool.Rent(sz),
                arrPool.Rent(sz),
                arrPool.Rent(sz),
            };

            foreach (var ra in rentedArrs)
            {
                arrPool.Return(ra);
            }

            for (int i = 0; i < rentedArrs.Count; i++)
            {
                var rentAgain = arrPool.Rent(sz);
                
                var existed = rentedArrs.FirstOrDefault(ra => ra.GetHashCode() == rentAgain.GetHashCode());
                Assert.NotNull(existed);
            }
        }
    }
    
    [Fact]
    public void ArrayPoolDefaultBehaviourClearWorks()
    {
        var fixedSize = 10;
        var arrPool = ArrayPoolUsage<int>.Create();
        
        List<int[]> rentedArrs = new List<int[]>
        {
            arrPool.Rent(fixedSize),
            arrPool.Rent(fixedSize),
            arrPool.Rent(fixedSize),
            arrPool.Rent(fixedSize),
            arrPool.Rent(fixedSize),
        };

        foreach (var ra in rentedArrs)
        {
            for (int i = 0; i < fixedSize; i++)
            {
                ra[i] = i * 2;
            }
        }

        foreach (var ra in rentedArrs)
        {
            arrPool.ReturnAndClean(ra);
        }

        for (int i = 0; i < rentedArrs.Count; i++)
        {
            var rentAgain = arrPool.Rent(fixedSize);
            
            //Assert.Contains(rentAgain, rentedArrs); // проверяет элементы массива, а нам важна уникальность ссылки.
            
            var existed = rentedArrs.FirstOrDefault(ra => ra.GetHashCode() == rentAgain.GetHashCode());
            Assert.NotNull(existed);
            
            // ВАЖНО ИСПОЛЬЗОВАТЬ фиксированный размер, указанный изначально, пул может вернуть размер больше, minSize а не FIXED SIZE.
            for (int j = 0; j < fixedSize; j++)
            {
                Assert.Equal(0, existed[j]);
            }
        }
    }
}