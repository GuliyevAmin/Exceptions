
using Exceptions.Exceptions;

namespace Exceptions
{
    public class MeetingSchedule
    {
        Meeting[] _meetings = new Meeting[0];

        public void SetMeeting(string fullName, DateTime from, DateTime to)
        {
            if (from >= to)
            {
                throw new WrongDateIntervalException();
            }
            foreach (Meeting meeting in _meetings)
            {
                if (from < meeting.FromDate || to > meeting.ToDate)
                {
                    throw new ReservedDateIntervalException();
                }
            }

            Meeting newMeeting = new Meeting(fullName, from, to);
            Meeting[] updateMeetings = new Meeting[_meetings.Length + 1];
            for (int i = 0; i < _meetings.Length; i++)
            {
                updateMeetings[i] = _meetings[i];
            }
            updateMeetings[updateMeetings.Length - 1] = newMeeting;
            _meetings = updateMeetings;

        }
    }
}
