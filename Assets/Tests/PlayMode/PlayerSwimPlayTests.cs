using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Gene.Tests.PlayMode
{
    public class PlayerSwimPlayTests
    {
        [UnityTest]
        public IEnumerator NoInput_PlayerDoesNotSinkOrDrift()
        {
            SceneManager.LoadScene("Boot");
            yield return null;
            var rb = GameObject.Find("Player").GetComponent<Rigidbody2D>();
            var start = rb.position;

            yield return new WaitForSeconds(0.5f);

            Assert.AreEqual(start, rb.position);
            Assert.AreEqual(Vector2.zero, rb.linearVelocity);
        }
    }
}
