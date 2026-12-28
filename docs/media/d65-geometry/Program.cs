using Veyr;
using UnityEngine;
using System.Text.Json;
var opt=new JsonSerializerOptions{IncludeFields=true};
var root="Assets/DepartmentOfOrder/Content/Resources/";
var book=JsonSerializer.Deserialize<Book>(File.ReadAllText(root+"Docket.json"),opt);
var copy=JsonSerializer.Deserialize<AftermathBook>(File.ReadAllText(root+"Aftermath.json"),opt);
var samples=CityPlan.Samples(book,copy).Concat(CityPlan.Samples(book,copy,true)).ToArray();
var places=CastLifePlaces.All.Where(p=>CastLifePlaces.IsStreet(p.Area)).ToArray();
int comparisons=0, collisions=0; var checkedVariants=new HashSet<string>();
Bounds Box(CityPlan.Part a){var b=new Bounds(a.at,Vector3.zero);foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})foreach(int k in new[]{-1,1})b.Encapsulate(a.at+a.turn*new Vector3(i*a.size.x/2,j*a.size.y/2,k*a.size.z/2));return b;}
bool Hit(CastLifePlaces.Place a,Bounds b){if(b.max.y<.05f||b.min.y>2.2f)return false;float dx=a.X-Math.Clamp(a.X,b.min.x,b.max.x),dz=a.Z-Math.Clamp(a.Z,b.min.z,b.max.z);return dx*dx+dz*dz<a.Radius*a.Radius;}
foreach(var a in places)
foreach(var s in samples.Where(s=>s.ward==a.Area&&s.day<=a.Day))
{
    var p=new CityPlan(s,id=>id);comparisons++;checkedVariants.Add($"{s.id}/{s.stage}/{s.option}/{s.reacting}/{s.label}");
    int n=p.parts.Count(v=>Hit(a,Box(v)))+p.solids.Count(v=>Hit(a,v))+p.people.Count(v=>Hit(a,new Bounds(v.at+new Vector3(0,.9f,0),new Vector3(.9f,1.8f,.9f))));
    if(n>0){collisions++;Console.WriteLine($"CONFLICT {a.Moment} day{a.Day} / {s.id} stage{s.stage} answer{s.option} first{s.day} reacting{s.reacting}: {n}");}
}
Console.WriteLine($"D65: {samples.Select(s=>s.id).Distinct().Count()} consequence IDs, {samples.Length} source variants, {comparisons} active-day placement/variant comparisons ({checkedVariants.Count} distinct applicable variants), {collisions} intersecting combinations");
return collisions==0?0:1;
