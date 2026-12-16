using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Urbanworks.Application
{
    // Leitor JSON estrito para os arquivos de pacote (M3.2). Ao contrário do
    // DataContractJsonSerializer, permite recusar chaves desconhecidas e duplicadas,
    // o que a validação do pacote exige (um pacote inválido nunca carrega em parte).
    public sealed class JsonNode
    {
        public enum NodeKind { Object, Array, String, Number, Bool, Null }
        public NodeKind Kind {get;}
        public string Path {get;}
        private readonly List<KeyValuePair<string,JsonNode>> members;
        private readonly List<JsonNode> items;
        private readonly string text;
        private readonly double number;
        private readonly bool flag;

        private JsonNode(NodeKind kind,string path,List<KeyValuePair<string,JsonNode>> members=null,List<JsonNode> items=null,
            string text=null,double number=0,bool flag=false)
        {Kind=kind;Path=path;this.members=members;this.items=items;this.text=text;this.number=number;this.flag=flag;}

        public static JsonNode Parse(string source,string file)
        {
            var reader=new Reader(source??"",file);
            var root=reader.Value("$");
            reader.SkipSpace();
            if(!reader.End)throw reader.Fail("conteúdo após o fim do documento");
            return root;
        }

        public IReadOnlyList<KeyValuePair<string,JsonNode>> Members => Kind==NodeKind.Object?members:throw Error("esperado um objeto");
        public IReadOnlyList<JsonNode> Items => Kind==NodeKind.Array?items:throw Error("esperada uma lista");
        public string AsString => Kind==NodeKind.String?text:throw Error("esperado um texto");
        public double AsNumber => Kind==NodeKind.Number?number:throw Error("esperado um número");
        public bool AsBool => Kind==NodeKind.Bool?flag:throw Error("esperado true ou false");

        public JsonNode Get(string key)
        {
            foreach(var m in Members)if(m.Key==key)return m.Value;
            return null;
        }
        public JsonNode Require(string key)=>Get(key)??throw Error($"campo obrigatório ausente: {key}");
        public bool Has(string key)=>Get(key)!=null;

        // Recusa qualquer chave fora da lista permitida.
        public JsonNode Only(params string[] allowed)
        {
            foreach(var m in Members)
                if(Array.IndexOf(allowed,m.Key)<0)throw Error($"campo não permitido: {m.Key}");
            return this;
        }

        public InvalidOperationException Error(string message)=>new InvalidOperationException(Path+": "+message);

        private sealed class Reader
        {
            private readonly string s;private readonly string file;private int i;
            public Reader(string s,string file){this.s=s;this.file=file;}
            public bool End=>i>=s.Length;
            public InvalidOperationException Fail(string message)=>new InvalidOperationException($"{file}: posição {i}: {message}");
            public void SkipSpace(){while(i<s.Length && (s[i]==' '||s[i]=='\t'||s[i]=='\n'||s[i]=='\r'||s[i]=='﻿'))i++;}

            public JsonNode Value(string path)
            {
                SkipSpace();
                if(End)throw Fail("fim inesperado");
                char c=s[i];
                if(c=='{')return Object(path);
                if(c=='[')return Array(path);
                if(c=='"')return new JsonNode(NodeKind.String,path,text:String());
                if(c=='t' && Match("true"))return new JsonNode(NodeKind.Bool,path,flag:true);
                if(c=='f' && Match("false"))return new JsonNode(NodeKind.Bool,path,flag:false);
                if(c=='n' && Match("null"))return new JsonNode(NodeKind.Null,path);
                if(c=='-' || (c>='0' && c<='9'))return new JsonNode(NodeKind.Number,path,number:Number());
                throw Fail($"caractere inesperado '{c}'");
            }

            private bool Match(string word)
            {
                if(string.CompareOrdinal(s,i,word,0,word.Length)!=0)return false;
                i+=word.Length;return true;
            }

            private JsonNode Object(string path)
            {
                i++;var list=new List<KeyValuePair<string,JsonNode>>();var seen=new HashSet<string>();
                SkipSpace();
                if(!End && s[i]=='}'){i++;return new JsonNode(NodeKind.Object,path,members:list);}
                while(true)
                {
                    SkipSpace();
                    if(End || s[i]!='"')throw Fail("esperado nome de campo");
                    string key=String();
                    if(!seen.Add(key))throw Fail($"campo duplicado: {key}");
                    SkipSpace();
                    if(End || s[i]!=':')throw Fail("esperado ':'");
                    i++;
                    list.Add(new KeyValuePair<string,JsonNode>(key,Value(path+"."+key)));
                    SkipSpace();
                    if(End)throw Fail("objeto não terminado");
                    if(s[i]==','){i++;continue;}
                    if(s[i]=='}'){i++;return new JsonNode(NodeKind.Object,path,members:list);}
                    throw Fail("esperado ',' ou '}'");
                }
            }

            private JsonNode Array(string path)
            {
                i++;var list=new List<JsonNode>();
                SkipSpace();
                if(!End && s[i]==']'){i++;return new JsonNode(NodeKind.Array,path,items:list);}
                while(true)
                {
                    list.Add(Value(path+"["+list.Count+"]"));
                    SkipSpace();
                    if(End)throw Fail("lista não terminada");
                    if(s[i]==','){i++;continue;}
                    if(s[i]==']'){i++;return new JsonNode(NodeKind.Array,path,items:list);}
                    throw Fail("esperado ',' ou ']'");
                }
            }

            private string String()
            {
                i++;var b=new StringBuilder();
                while(true)
                {
                    if(End)throw Fail("texto não terminado");
                    char c=s[i++];
                    if(c=='"')return b.ToString();
                    if(c<' ')throw Fail("caractere de controle em texto");
                    if(c!='\\'){b.Append(c);continue;}
                    if(End)throw Fail("escape incompleto");
                    char e=s[i++];
                    switch(e)
                    {
                        case '"':b.Append('"');break;case '\\':b.Append('\\');break;case '/':b.Append('/');break;
                        case 'b':b.Append('\b');break;case 'f':b.Append('\f');break;case 'n':b.Append('\n');break;
                        case 'r':b.Append('\r');break;case 't':b.Append('\t');break;
                        case 'u':
                            if(i+4>s.Length)throw Fail("escape \\u incompleto");
                            b.Append((char)int.Parse(s.Substring(i,4),NumberStyles.HexNumber,CultureInfo.InvariantCulture));i+=4;break;
                        default:throw Fail($"escape inválido \\{e}");
                    }
                }
            }

            private double Number()
            {
                int start=i;
                if(s[i]=='-')i++;
                while(i<s.Length && (char.IsDigit(s[i]) || s[i]=='.' || s[i]=='e' || s[i]=='E' || s[i]=='+' || s[i]=='-'))i++;
                if(!double.TryParse(s.Substring(start,i-start),NumberStyles.Float,CultureInfo.InvariantCulture,out double value) ||
                    double.IsNaN(value) || double.IsInfinity(value))
                    throw Fail("número inválido");
                return value;
            }
        }
    }
}
