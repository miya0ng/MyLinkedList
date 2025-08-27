// 문자열 연결 리스트 테스트
using System.Collections.Generic;

Console.WriteLine("=== 문자열 연결 리스트 테스트 ===");
var stringList = new MyLinkedList<string>();

stringList.AddLast("검");
stringList.AddLast("방패");
stringList.AddLast("물약");

Console.WriteLine($"아이템 개수: {stringList.Count}");  // 3
//add 할때마다 count 세라. 순회할때 세는것보다 나을거다

Console.WriteLine("순방향 탐색:");
foreach (var item in stringList)
{
    Console.WriteLine(item);
}
//검, 방패, 물약

var shieldNode = stringList.Find("방패"); // 노드찾기
stringList.AddBefore(shieldNode, "활"); //이 노드의 앞에 넣기

Console.WriteLine("\n활 삽입 후:");
foreach (var item in stringList)
{
    Console.WriteLine(item);
}
// 검, 활, 방패, 물약

//// 역방향 탐색 테스트
//Console.WriteLine("\n역방향 탐색:");
//var current = stringList.Last;
//while (current != null)
//{
//    Console.WriteLine(current.Value);
//    current = current.Previous; //이전노드로 바꿔주고 반복함. 역방향.
//}
//// 물약, 방패, 활, 검

//// 전투 턴 시스템 테스트
//Console.WriteLine("\\n=== 전투 턴 시스템 테스트 ===");
//var turnOrder = new MyLinkedList<Character>();

//var warrior = new Character("전사", 100);
//var mage = new Character("마법사", 80);
//var archer = new Character("궁수", 90);

//turnOrder.AddLast(warrior);
//turnOrder.AddLast(mage);
//turnOrder.AddLast(archer);

//Console.WriteLine("초기 턴 순서:");
//foreach (var character in turnOrder)
//{
//    Console.WriteLine(character);
//}

//// 마법사가 스킬을 사용해서 다음 턴으로 이동
//var mageNode = turnOrder.Find(mage);
////turnOrder.Remove(mageNode); // 삭제하고 넣는거?
//turnOrder.AddAfter(turnOrder.Find(archer), mageNode.Value);

//Console.WriteLine("\\n마법사 스킬 사용 후 턴 순서:");
//foreach (var character in turnOrder)
//{
//    Console.WriteLine(character);
//}

//// 전사가 기절해서 턴 순서에서 제거
////turnOrder.Remove(warrior);
//Console.WriteLine("\\n전사 기절 후 턴 순서:");
//foreach (var character in turnOrder)
//{
//    Console.WriteLine(character);
//}

//Console.WriteLine($"\\n현재 턴 수: {turnOrder.Count}");  // 2

//public class Character
//{
//    public string Name { get; }
//    public int Health { get; set; }

//    public Character(string name, int health)
//    {
//        Name = name;
//        Health = health;
//    }

//    public override string ToString() => $"{Name} (HP: {Health})";

//    public override bool Equals(object obj)
//    {
//        return obj is Character other && Name == other.Name;
//    }

//    public override int GetHashCode() => Name.GetHashCode();
//}
