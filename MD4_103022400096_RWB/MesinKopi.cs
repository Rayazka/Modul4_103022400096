using System;
using System.Collections.Generic;
using System.Text;

namespace MD4_103022400096_RWB
{
    public class MesinKopi
    {
        public enum State
        {
            OFF, STANDBY, BREWING, MAINTENANCE
        }
        public enum Status
        {
            POWER_ON, POWER_OFF, START_BREW, FINISH_BREW, START_MAINTENANCE, STOP_MAINTENANCE
        }

        private State currState = State.OFF;

        public void changeState(Status status)
        {
            State prevStatus = currState;
            bool isValid = false;

            switch (currState)
            {
                case State.OFF:
                    if (status == Status.POWER_ON)
                    {
                        currState = State.STANDBY;
                        isValid = true;
                    }
                    break;
                case State.STANDBY:
                    if (status == Status.START_BREW)
                    {
                        currState = State.BREWING;
                        isValid = true;
                    }
                    else if (status == Status.START_MAINTENANCE)
                    {
                        currState = State.MAINTENANCE;
                        isValid = true;
                    }
                    else if (status == Status.POWER_OFF)
                    {
                        currState = State.OFF;
                        isValid = true;
                    }
                    break;
                case State.BREWING:
                    if (status == Status.FINISH_BREW)
                    {
                        currState = State.STANDBY;
                        isValid = true;
                    }
                    break;
                case State.MAINTENANCE:
                    if (status == Status.STOP_MAINTENANCE)
                    {
                        currState = State.STANDBY;
                        isValid = true;
                    }
                    break;
            }
            if (isValid)
            {
                Console.WriteLine($"Mesin {prevStatus} berubah menjadi {currState}");
            }
            else
            {
                Console.WriteLine("Perubahan State tidak valid");
            }
        }
    }
}
