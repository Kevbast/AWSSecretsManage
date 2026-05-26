using AWSSecretsManage.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AWSSecretsManage
{
    public class ClaseTest
    {
        private KeysModel key;
        public ClaseTest(KeysModel key)
        {
            this.key = key;
        }
        public string GetAPiKey() { return key.Api; }

    }
}
