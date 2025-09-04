using Dal.Do;
using Dal.DalApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.Dalimplemation
{
    public class MeetingRepo:IMeetingRepo
    {
        serverContext serverContext;

        public List<Meeting> GetAll()
        {
            IEnumerable<Meeting> meeting = serverContext.Meetings;

            return new List<Meeting>();
        }

        public Meeting Add(Meeting meeting)
        {
            serverContext.Meetings.Add(meeting);
            serverContext.SaveChanges();
            return meeting;
        }
        public Meeting Update(Meeting meeting, int id)
        {
            Meeting meetingToUpdate = serverContext.Meetings.FirstOrDefault(bride => bride.Id == id);
            if (meetingToUpdate != null)
            {
                meeting.Time = meetingToUpdate.Time;
                meeting.Id = meetingToUpdate.Id;
                meeting.BridesId = meetingToUpdate.Id;
                meeting.Brides = meetingToUpdate.Brides;
                meeting.PractyId = meetingToUpdate.PractyId;
                meeting.Practy = meetingToUpdate.Practy;
                serverContext.SaveChanges();
                return meeting;

            }
            return null;

        }
        public Meeting Delete(int id)
        {
            Meeting meetingToUpdate = serverContext.Meetings.FirstOrDefault(bride => bride.Id == id);
            if (meetingToUpdate != null)
            {
                serverContext.Remove(meetingToUpdate);
                serverContext.SaveChanges();
                return meetingToUpdate;
            }
            return null;
        }
    }
}
