namespace MockHardWork;

public static class HardWork
{
    public static long DoWork(long x)
    {
        long sum = 0;
        for (long i = 0; i < 150_000; i++)
        {
            sum += (x + i) % 7;
        }
        return sum;
    }
}