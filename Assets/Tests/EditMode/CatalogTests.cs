using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;

namespace Urai.Tests
{
    public class CatalogTests
    {
        [Test]
        public void EveryProductIsARealItem()
        {
            foreach (var def in Catalog.All)
                foreach (ToolType tool in Enum.GetValues(typeof(ToolType)))
                    foreach (var product in Catalog.Rule(def,tool).Products())
                        Assert.IsTrue(Catalog.Exists(product),$"{def.id} + {tool} menghasilkan '{product}' yang tidak ada di Catalog");
        }

        [Test]
        public void EveryPackageCanReachItsSixElements()
        {
            for (int i=0;i<Catalog.Packages.Length;i++)
            {
                var reach=Catalog.Packages[i].SelectMany(Catalog.Reach).ToHashSet();
                var targets=Elements.OfPackage(i);
                Assert.AreEqual(6,targets.Count,$"Package {i+1} harus punya 6 unsur");
                foreach (var info in targets)
                {
                    Assert.IsTrue(reach.Contains(info.symbol),$"Package {i+1} tidak bisa mencapai {info.symbol}");
                    Assert.IsNotNull(Catalog.ResendFor(info.symbol,i),$"Tidak ada barang kirim ulang untuk {info.symbol}");
                }
            }
        }

        [Test]
        public void ElementsAreUniqueAndComplete()
        {
            Assert.AreEqual(18,Elements.All.Length);
            Assert.AreEqual(18,Elements.All.Select(e => e.symbol).Distinct().Count());
            foreach (var info in Elements.All)
                Assert.IsTrue(Catalog.All.Any(d => d.element==info.symbol),$"Tidak ada barang yang memberi unsur {info.symbol}");
        }

        [Test]
        public void EveryItemHasAPrefab()
        {
            var library=AssetDatabase.LoadAssetAtPath<ItemLibrary>("Assets/Data/ItemLibrary.asset");
            Assert.IsNotNull(library,"Jalankan Tools → Back to Atoms → Build Game");
            Assert.IsNotNull(library.box,"Prefab kardus belum dipasang");
            foreach (var def in Catalog.All) Assert.IsNotNull(library.Prefab(def.id),$"Prefab untuk {def.id} belum ada");
        }

        // Tidak ada barang yang hilang tanpa hasil (DESIGN_SYSTEM 3.2), kecuali gas hasil akhir.
        [Test]
        public void TransformationsAlwaysLeaveSomething()
        {
            foreach (var def in Catalog.All)
                foreach (ToolType tool in Enum.GetValues(typeof(ToolType)))
                {
                    var rule=Catalog.Rule(def,tool);
                    if (!rule.Transforms || rule.change==Change.Slice) continue;
                    Assert.IsTrue(rule.Products().Any(),$"{def.id} + {tool} menghilangkan barang tanpa hasil");
                }
        }
    }
}
