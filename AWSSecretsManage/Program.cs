

using AWSSecretsManage;
using AWSSecretsManage.Models;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System.Text.Json.Serialization;

Console.WriteLine("Ejemplo secretos AWS");
string miSecreto = await AWSSecretsManage.Helpers.HelperSecretManager.GetSecretAsync();
Console.WriteLine("Mi secreto es: {0}", miSecreto);
//MAPEAMOS EL SECRETO A NUESTRO MODELO
KeysModel model= JsonConvert.DeserializeObject<KeysModel>(miSecreto);
Console.WriteLine("Mi secreto mapeado es: {0}", model.MySql);
Console.WriteLine("Mi secreto mapeado es: {0}", model.Bucket);
Console.WriteLine("Mi secreto mapeado es: {0}", model.Api);

var provider = new ServiceCollection()
    .AddTransient<ClaseTest>()
    .AddSingleton<KeysModel>(x=>model).BuildServiceProvider();
//LA INYECCION ESTÁ RESUELTA Y VAMOS A COMPROBAR LA FUNCIONALIDAD
var claseTest = provider.GetService<ClaseTest>();
Console.WriteLine("Api Key: "+claseTest.GetAPiKey());