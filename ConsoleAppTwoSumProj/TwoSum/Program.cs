using TwoSumProj.Services;

var service = new TwoSumService();
var response = service.TwoSum([2, 7, 11, 15], 9);

Console.WriteLine(string.Join(Environment.NewLine, response));
