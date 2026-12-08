using OOP_PROJECT.COMMON;
using OOP_PROJECT.TRAIN;
using OOP_PROJECT.USER;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Net.Http.Headers;

using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace OOP_PROJECT.ADMIN
{
    internal class SERVICE
    {
        TrainModel trainmodel = new TrainModel();
        USERREPOSITORY _userrepo = new USERREPOSITORY();
        TrainRepository _trainrepo = new TrainRepository();
        REPOSITORY repo = new REPOSITORY();
        public SERVICE() { }
        public void savetrain(TrainModel model)
        {
            
            _trainrepo.AddTrain(model);
        }
        
        public bool removetrain(string name)
        {
            List<TrainModel> all = _trainrepo.GetAllTrains();
            int count = 0;
            foreach (TrainModel train in all)
            {
                if (train.trainName == name) {
                    all.RemoveAt(count);

                   
                    return true;
                }

                count++;
            }

            return false;
        }
        public void updatetrain(string name,int newseats,int newfare)
        {
            
            List<TrainModel> all = _trainrepo.GetAllTrains();
            foreach(TrainModel train in all)
            {
                
                if (train.trainName == name) {
                    train.seats = newseats;
                    train.fare = newfare;
                    
                    _trainrepo.AddTrain(train);
                    break;


                }
                
            }
            
        }
        public bool pass(string username,string pass) {
            if (username == "saad" && pass == "1234") {
                return true;
            }
            else
            {
                return false;
            }

                }
        public List<USERMODEL> readuserdata()
        {
            List<USERMODEL> list = _userrepo.ReadAllUsers();
            return list;
        }

        

    }
}
