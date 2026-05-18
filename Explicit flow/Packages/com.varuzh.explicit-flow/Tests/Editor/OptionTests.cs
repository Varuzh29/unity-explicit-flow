using System;
using NUnit.Framework;
using UnityEngine;

namespace Varuzh.ExplicitFlow.Tests
{
    public class OptionTests
    {
        [Test]
        public void Some_WithValue_ReturnsSome()
        {
            var option = Option<int>.Some(10);

            Assert.IsTrue(option.IsSome);
            Assert.AreEqual(10, option.Unwrap());
        }

        [Test]
        public void Some_WithNull_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => { Option<string>.Some(null); });
        }

        [Test]
        public void None_ReturnsNone()
        {
            var option = Option<int>.None;

            Assert.IsTrue(option.IsNone);
        }

        [Test]
        public void FromNullable_WithValue_ReturnsSome()
        {
            var option = Option<string>.FromNullable("hello");

            Assert.IsTrue(option.IsSome);
            Assert.AreEqual("hello", option.Unwrap());
        }

        [Test]
        public void FromNullable_WithNull_ReturnsNone()
        {
            var option = Option<string>.FromNullable(null);

            Assert.IsTrue(option.IsNone);
        }

        [Test]
        public void Unwrap_WhenNone_ThrowsInvalidOperationException()
        {
            var option = Option<int>.None;

            Assert.Throws<InvalidOperationException>(() => { option.Unwrap(); });
        }

        [Test]
        public void Expect_WhenNone_ThrowsInvalidOperationExceptionWithMessage()
        {
            var option = Option<int>.None;

            var exception = Assert.Throws<InvalidOperationException>(() => { option.Expect("Expected value"); });

            Assert.AreEqual("Expected value", exception.Message);
        }

        [Test]
        public void UnwrapOr_WhenSome_ReturnsValue()
        {
            var option = Option<int>.Some(5);

            var result = option.UnwrapOr(10);

            Assert.AreEqual(5, result);
        }

        [Test]
        public void UnwrapOr_WhenNone_ReturnsFallback()
        {
            var option = Option<int>.None;

            var result = option.UnwrapOr(10);

            Assert.AreEqual(10, result);
        }

        [Test]
        public void UnwrapOrElse_WhenSome_ReturnsValueAndDoesNotCallFallback()
        {
            var called = false;
            var option = Option<int>.Some(5);

            var result = option.UnwrapOrElse(() =>
            {
                called = true;
                return 10;
            });

            Assert.AreEqual(5, result);
            Assert.IsFalse(called);
        }

        [Test]
        public void UnwrapOrElse_WhenNone_CallsFallback()
        {
            var called = false;
            var option = Option<int>.None;

            var result = option.UnwrapOrElse(() =>
            {
                called = true;
                return 10;
            });

            Assert.AreEqual(10, result);
            Assert.IsTrue(called);
        }

        [Test]
        public void UnwrapOrElse_WithNullFallback_ThrowsArgumentNullException()
        {
            var option = Option<int>.None;

            Assert.Throws<ArgumentNullException>(() => { option.UnwrapOrElse(null); });
        }

        [Test]
        public void Map_WhenSome_ReturnsMappedSome()
        {
            var option = Option<int>.Some(5);

            var mapped = option.Map(x => x * 2);

            Assert.IsTrue(mapped.IsSome);
            Assert.AreEqual(10, mapped.Unwrap());
        }

        [Test]
        public void Map_WhenNone_ReturnsNone()
        {
            var option = Option<int>.None;

            var mapped = option.Map(x => x * 2);

            Assert.IsTrue(mapped.IsNone);
        }

        [Test]
        public void Map_WhenMapperReturnsNull_ReturnsNone()
        {
            var option = Option<string>.Some("hello");

            var mapped = option.Map<string>(_ => null);

            Assert.IsTrue(mapped.IsNone);
        }

        [Test]
        public void Map_WithNullMapper_ThrowsArgumentNullException()
        {
            var option = Option<int>.Some(5);

            Assert.Throws<ArgumentNullException>(() => { option.Map<int>(null); });
        }

        [Test]
        public void AndThen_WhenSome_ReturnsBinderResult()
        {
            var option = Option<int>.Some(5);

            var result = option.AndThen(x => Option<string>.Some($"value:{x}"));

            Assert.IsTrue(result.IsSome);
            Assert.AreEqual("value:5", result.Unwrap());
        }

        [Test]
        public void AndThen_WhenNone_DoesNotCallBinderAndReturnsNone()
        {
            var called = false;
            var option = Option<int>.None;

            var result = option.AndThen(x =>
            {
                called = true;
                return Option<string>.Some($"value:{x}");
            });

            Assert.IsTrue(result.IsNone);
            Assert.IsFalse(called);
        }

        [Test]
        public void AndThen_WithNullBinder_ThrowsArgumentNullException()
        {
            var option = Option<int>.Some(5);

            Assert.Throws<ArgumentNullException>(() => { option.AndThen<string>(null); });
        }

        [Test]
        public void Where_WhenSomeAndPredicateTrue_ReturnsSome()
        {
            var option = Option<int>.Some(10);

            var result = option.Where(x => x > 5);

            Assert.IsTrue(result.IsSome);
            Assert.AreEqual(10, result.Unwrap());
        }

        [Test]
        public void Where_WhenSomeAndPredicateFalse_ReturnsNone()
        {
            var option = Option<int>.Some(10);

            var result = option.Where(x => x > 20);

            Assert.IsTrue(result.IsNone);
        }

        [Test]
        public void Where_WhenNone_DoesNotCallPredicateAndReturnsNone()
        {
            var called = false;
            var option = Option<int>.None;

            var result = option.Where(_ =>
            {
                called = true;
                return true;
            });

            Assert.IsTrue(result.IsNone);
            Assert.IsFalse(called);
        }

        [Test]
        public void Where_WithNullPredicate_ThrowsArgumentNullException()
        {
            var option = Option<int>.Some(10);

            Assert.Throws<ArgumentNullException>(() => { option.Where(null); });
        }

        [Test]
        public void Or_WhenSome_ReturnsOriginal()
        {
            var option = Option<int>.Some(1);
            var fallback = Option<int>.Some(2);

            var result = option.Or(fallback);

            Assert.AreEqual(1, result.Unwrap());
        }

        [Test]
        public void Or_WhenNone_ReturnsFallback()
        {
            var option = Option<int>.None;
            var fallback = Option<int>.Some(2);

            var result = option.Or(fallback);

            Assert.AreEqual(2, result.Unwrap());
        }

        [Test]
        public void OrElse_WhenSome_DoesNotCallFallback()
        {
            var called = false;
            var option = Option<int>.Some(1);

            var result = option.OrElse(() =>
            {
                called = true;
                return Option<int>.Some(2);
            });

            Assert.AreEqual(1, result.Unwrap());
            Assert.IsFalse(called);
        }

        [Test]
        public void OrElse_WhenNone_CallsFallback()
        {
            var called = false;
            var option = Option<int>.None;

            var result = option.OrElse(() =>
            {
                called = true;
                return Option<int>.Some(2);
            });

            Assert.AreEqual(2, result.Unwrap());
            Assert.IsTrue(called);
        }

        [Test]
        public void OrElse_WithNullFallback_ThrowsArgumentNullException()
        {
            var option = Option<int>.None;

            Assert.Throws<ArgumentNullException>(() => { option.OrElse(null); });
        }

        [Test]
        public void Match_WithReturnValue_WhenSome_CallsSome()
        {
            var option = Option<int>.Some(5);

            var result = option.Match(
                some: x => x * 2,
                none: () => -1
            );

            Assert.AreEqual(10, result);
        }

        [Test]
        public void Match_WithReturnValue_WhenNone_CallsNone()
        {
            var option = Option<int>.None;

            var result = option.Match(
                some: x => x * 2,
                none: () => -1
            );

            Assert.AreEqual(-1, result);
        }

        [Test]
        public void Match_WithActions_WhenSome_CallsSome()
        {
            var someCalled = false;
            var noneCalled = false;
            var option = Option<int>.Some(5);

            option.Match(
                some: x =>
                {
                    someCalled = true;
                    Assert.AreEqual(5, x);
                },
                none: () => noneCalled = true
            );

            Assert.IsTrue(someCalled);
            Assert.IsFalse(noneCalled);
        }

        [Test]
        public void Match_WithActions_WhenNone_CallsNone()
        {
            var someCalled = false;
            var noneCalled = false;
            var option = Option<int>.None;

            option.Match(
                some: _ => someCalled = true,
                none: () => noneCalled = true
            );

            Assert.IsFalse(someCalled);
            Assert.IsTrue(noneCalled);
        }

        [Test]
        public void Match_WithNullSome_ThrowsArgumentNullException()
        {
            var option = Option<int>.Some(5);

            Assert.Throws<ArgumentNullException>(() => { option.Match(null, () => 0); });
        }

        [Test]
        public void Match_WithNullNone_ThrowsArgumentNullException()
        {
            var option = Option<int>.Some(5);

            Assert.Throws<ArgumentNullException>(() => { option.Match(x => x, null); });
        }

        [Test]
        public void IfSome_WhenSome_CallsAction()
        {
            var called = false;
            var option = Option<int>.Some(5);

            option.IfSome(x =>
            {
                called = true;
                Assert.AreEqual(5, x);
            });

            Assert.IsTrue(called);
        }

        [Test]
        public void IfSome_WhenNone_DoesNotCallAction()
        {
            var called = false;
            var option = Option<int>.None;

            option.IfSome(_ => called = true);

            Assert.IsFalse(called);
        }

        [Test]
        public void IfNone_WhenNone_CallsAction()
        {
            var called = false;
            var option = Option<int>.None;

            option.IfNone(() => called = true);

            Assert.IsTrue(called);
        }

        [Test]
        public void IfNone_WhenSome_DoesNotCallAction()
        {
            var called = false;
            var option = Option<int>.Some(5);

            option.IfNone(() => called = true);

            Assert.IsFalse(called);
        }

        [Test]
        public void Inspect_WhenSome_CallsActionAndReturnsSameOption()
        {
            var called = false;
            var option = Option<int>.Some(5);

            var result = option.Inspect(x =>
            {
                called = true;
                Assert.AreEqual(5, x);
            });

            Assert.IsTrue(called);
            Assert.AreEqual(5, result.Unwrap());
        }

        [Test]
        public void Inspect_WhenNone_DoesNotCallActionAndReturnsNone()
        {
            var called = false;
            var option = Option<int>.None;

            var result = option.Inspect(_ => called = true);

            Assert.IsFalse(called);
            Assert.IsTrue(result.IsNone);
        }

        [Test]
        public void Inspect_WithNullAction_WhenSome_ThrowsArgumentNullException()
        {
            var option = Option<int>.Some(5);

            Assert.Throws<ArgumentNullException>(() => { option.Inspect(null); });
        }

        [Test]
        public void Inspect_WithNullAction_WhenNone_ThrowsArgumentNullException()
        {
            var option = Option<int>.None;

            Assert.Throws<ArgumentNullException>(() => { option.Inspect(null); });
        }

        [Test]
        public void InspectNone_WhenNone_CallsActionAndReturnsNone()
        {
            var called = false;
            var option = Option<int>.None;

            var result = option.InspectNone(() => called = true);

            Assert.IsTrue(called);
            Assert.IsTrue(result.IsNone);
        }

        [Test]
        public void InspectNone_WhenSome_DoesNotCallActionAndReturnsSameOption()
        {
            var called = false;
            var option = Option<int>.Some(5);

            var result = option.InspectNone(() => called = true);

            Assert.IsFalse(called);
            Assert.AreEqual(5, result.Unwrap());
        }

        [Test]
        public void InspectNone_WithNullAction_WhenSome_ThrowsArgumentNullException()
        {
            var option = Option<int>.Some(5);

            Assert.Throws<ArgumentNullException>(() => { option.InspectNone(null); });
        }

        [Test]
        public void InspectNone_WithNullAction_WhenNone_ThrowsArgumentNullException()
        {
            var option = Option<int>.None;

            Assert.Throws<ArgumentNullException>(() => { option.InspectNone(null); });
        }

        [Test]
        public void ToString_WhenSome_ReturnsSomeWithValue()
        {
            var option = Option<int>.Some(5);

            Assert.AreEqual("Some(5)", option.ToString());
        }

        [Test]
        public void ToString_WhenNone_ReturnsNone()
        {
            var option = Option<int>.None;

            Assert.AreEqual("None", option.ToString());
        }

        [Test]
        public void AsOption_WithReferenceValue_ReturnsSome()
        {
            var value = "hello";

            var option = value.AsOption();

            Assert.IsTrue(option.IsSome);
            Assert.AreEqual("hello", option.Unwrap());
        }

        [Test]
        public void AsOption_WithNullReference_ReturnsNone()
        {
            string value = null;

            var option = value.AsOption();

            Assert.IsTrue(option.IsNone);
        }

        [Test]
        public void AsOption_WithNullableValue_ReturnsSome()
        {
            int? value = 10;

            var option = value.AsOption();

            Assert.IsTrue(option.IsSome);
            Assert.AreEqual(10, option.Unwrap());
        }

        [Test]
        public void AsOption_WithNullNullable_ReturnsNone()
        {
            int? value = null;

            var option = value.AsOption();

            Assert.IsTrue(option.IsNone);
        }

        [Test]
        public void UnityObject_WhenAlive_IsSome()
        {
            var gameObject = new GameObject("Test Object");

            try
            {
                var option = Option<GameObject>.FromNullable(gameObject);

                Assert.IsTrue(option.IsSome);
                Assert.AreEqual(gameObject, option.Unwrap());
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(gameObject);
            }
        }

        [Test]
        public void UnityObject_WhenDestroyed_BecomesNone()
        {
            var gameObject = new GameObject("Test Object");

            var option = Option<GameObject>.FromNullable(gameObject);

            UnityEngine.Object.DestroyImmediate(gameObject);

            Assert.IsTrue(option.IsNone);
            Assert.IsFalse(option.IsSome);
        }

        [Test]
        public void UnityObject_WhenDestroyed_MatchCallsNone()
        {
            var gameObject = new GameObject("Test Object");

            var option = Option<GameObject>.FromNullable(gameObject);

            UnityEngine.Object.DestroyImmediate(gameObject);

            var someCalled = false;
            var noneCalled = false;

            option.Match(
                some: _ => someCalled = true,
                none: () => noneCalled = true
            );

            Assert.IsFalse(someCalled);
            Assert.IsTrue(noneCalled);
        }

        [Test]
        public void UnityObject_WhenDestroyed_MapReturnsNone()
        {
            var gameObject = new GameObject("Test Object");

            var option = Option<GameObject>.FromNullable(gameObject);

            UnityEngine.Object.DestroyImmediate(gameObject);

            var mapped = option.Map(x => x.name);

            Assert.IsTrue(mapped.IsNone);
        }
    }
}
