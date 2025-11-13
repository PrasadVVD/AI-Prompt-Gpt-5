// See https://aka.ms/new-console-template for more information
using Azure;
using Azure.AI.OpenAI;
using Azure.AI.OpenAI.Chat;
using OpenAI.Chat;

Console.WriteLine("Hello, World!");

var endpoint = new Uri("https://extg-mhskuthd-eastus2.cognitiveservices.azure.com/");
var model = "gpt-5-mini";
var deploymentName = "gpt-5-mini";
