using SterategyPattern;
using System.Xml.Linq;

//var packages = new List<Package>();
//packages.Add(new Package { Name = "Food", Description = "FoodTransfer", Weight = 150 });
//packages.Add(new Package { Name = "Electrical", Description = "ElectricalTransfer", Weight = 8 });
//packages.Add(new Package { Name = "Mechanical", Description = "MechanicalTransfer", Weight = 120 });

var package1 = new Package()
{
    Name = "Food",
    Description = "FoodTransfer",
    Weight = 110

};
var package2 = new Package()
{
    Name = "Electrical",
    Description = "ElectricalTransfer",
    Weight = 8

};
var package3 = new Package()
{
    Name = "Mechanical",
    Description = "MechanicalTransfer",
    Weight = 120

};


static ITransferSterategy SterategyType(int weight)
{

    if (weight < 10) return new TransferByAirPlain();
    if (weight >100 ) return new TransferByBoat();    
     
};