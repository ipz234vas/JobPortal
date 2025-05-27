using JobPortal.Data.Entities;

namespace JobPortal.Hubs
{
    public interface IJobClient
    {
        Task ReceiveNewJob(Job job);
    }
}
