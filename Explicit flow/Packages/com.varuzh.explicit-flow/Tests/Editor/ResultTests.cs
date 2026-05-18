using System;
using NUnit.Framework;
using UnityEngine;

namespace Varuzh.ExplicitFlow.Tests
{
    public class ResultTests
    {
        [Test]
        public void Ok_WithValue_ReturnsOk()
        {
            var result = Result<int, string>.Ok(10);

            Assert.IsTrue(result.IsOk);
            Assert.IsFalse(result.IsErr);
            Assert.IsFalse(result.IsDefault);
            Assert.AreEqual(10, result.Unwrap());
        }

        [Test]
        public void Err_WithError_ReturnsErr()
        {
            var result = Result<int, string>.Err("error");

            Assert.IsFalse(result.IsOk);
            Assert.IsTrue(result.IsErr);
            Assert.IsFalse(result.IsDefault);
            Assert.AreEqual("error", result.UnwrapErr());
        }

        [Test]
        public void Ok_WithNull_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => { Result<string, string>.Ok(null); });
        }

        [Test]
        public void Err_WithNull_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => { Result<string, string>.Err(null); });
        }

        [Test]
        public void DefaultResult_IsDefault()
        {
            var result = default(Result<int, string>);

            Assert.IsTrue(result.IsDefault);
            Assert.IsFalse(result.IsOk);
            Assert.IsFalse(result.IsErr);
        }

        [Test]
        public void DefaultResult_Unwrap_ThrowsInvalidOperationException()
        {
            var result = default(Result<int, string>);

            Assert.Throws<InvalidOperationException>(() => { result.Unwrap(); });
        }

        [Test]
        public void DefaultResult_UnwrapErr_ThrowsInvalidOperationException()
        {
            var result = default(Result<int, string>);

            Assert.Throws<InvalidOperationException>(() => { result.UnwrapErr(); });
        }

        [Test]
        public void Unwrap_WhenOk_ReturnsValue()
        {
            var result = Result<int, string>.Ok(42);

            Assert.AreEqual(42, result.Unwrap());
        }

        [Test]
        public void Unwrap_WhenErr_ThrowsInvalidOperationException()
        {
            var result = Result<int, string>.Err("failed");

            Assert.Throws<InvalidOperationException>(() => { result.Unwrap(); });
        }

        [Test]
        public void UnwrapErr_WhenErr_ReturnsError()
        {
            var result = Result<int, string>.Err("failed");

            Assert.AreEqual("failed", result.UnwrapErr());
        }

        [Test]
        public void UnwrapErr_WhenOk_ThrowsInvalidOperationException()
        {
            var result = Result<int, string>.Ok(42);

            Assert.Throws<InvalidOperationException>(() => { result.UnwrapErr(); });
        }

        [Test]
        public void Expect_WhenOk_ReturnsValue()
        {
            var result = Result<int, string>.Ok(5);

            Assert.AreEqual(5, result.Expect("Expected value"));
        }

        [Test]
        public void Expect_WhenErr_ThrowsInvalidOperationExceptionWithMessage()
        {
            var result = Result<int, string>.Err("failed");

            var exception = Assert.Throws<InvalidOperationException>(() => { result.Expect("Expected value"); });

            Assert.AreEqual("Expected value", exception.Message);
        }

        [Test]
        public void ExpectErr_WhenErr_ReturnsError()
        {
            var result = Result<int, string>.Err("failed");

            Assert.AreEqual("failed", result.ExpectErr("Expected error"));
        }

        [Test]
        public void ExpectErr_WhenOk_ThrowsInvalidOperationExceptionWithMessage()
        {
            var result = Result<int, string>.Ok(5);

            var exception = Assert.Throws<InvalidOperationException>(() => { result.ExpectErr("Expected error"); });

            Assert.AreEqual("Expected error", exception.Message);
        }

        [Test]
        public void UnwrapOr_WhenOk_ReturnsValue()
        {
            var result = Result<int, string>.Ok(5);

            Assert.AreEqual(5, result.UnwrapOr(10));
        }

        [Test]
        public void UnwrapOr_WhenErr_ReturnsFallback()
        {
            var result = Result<int, string>.Err("failed");

            Assert.AreEqual(10, result.UnwrapOr(10));
        }

        [Test]
        public void UnwrapOrElse_WhenOk_ReturnsValueAndDoesNotCallFallback()
        {
            var called = false;
            var result = Result<int, string>.Ok(5);

            var value = result.UnwrapOrElse(error =>
            {
                called = true;
                return 10;
            });

            Assert.AreEqual(5, value);
            Assert.IsFalse(called);
        }

        [Test]
        public void UnwrapOrElse_WhenErr_CallsFallback()
        {
            var called = false;
            var result = Result<int, string>.Err("failed");

            var value = result.UnwrapOrElse(error =>
            {
                called = true;
                Assert.AreEqual("failed", error);
                return 10;
            });

            Assert.AreEqual(10, value);
            Assert.IsTrue(called);
        }

        [Test]
        public void UnwrapOrElse_WithNullFallback_ThrowsArgumentNullException()
        {
            var result = Result<int, string>.Ok(5);

            Assert.Throws<ArgumentNullException>(() => { result.UnwrapOrElse(null); });
        }

        [Test]
        public void Map_WhenOk_ReturnsMappedOk()
        {
            var result = Result<int, string>.Ok(5);

            var mapped = result.Map(x => x * 2);

            Assert.IsTrue(mapped.IsOk);
            Assert.AreEqual(10, mapped.Unwrap());
        }

        [Test]
        public void Map_WhenErr_ReturnsSameErr()
        {
            var result = Result<int, string>.Err("failed");

            var mapped = result.Map(x => x * 2);

            Assert.IsTrue(mapped.IsErr);
            Assert.AreEqual("failed", mapped.UnwrapErr());
        }

        [Test]
        public void Map_WhenMapperReturnsNull_ThrowsArgumentNullException()
        {
            var result = Result<int, string>.Ok(5);

            Assert.Throws<ArgumentNullException>(() => { result.Map<string>(_ => null); });
        }

        [Test]
        public void Map_WithNullMapper_ThrowsArgumentNullException()
        {
            var result = Result<int, string>.Ok(5);

            Assert.Throws<ArgumentNullException>(() => { result.Map<int>(null); });
        }

        [Test]
        public void MapErr_WhenErr_ReturnsMappedErr()
        {
            var result = Result<int, string>.Err("failed");

            var mapped = result.MapErr(error => error.Length);

            Assert.IsTrue(mapped.IsErr);
            Assert.AreEqual(6, mapped.UnwrapErr());
        }

        [Test]
        public void MapErr_WhenOk_ReturnsSameOk()
        {
            var result = Result<int, string>.Ok(5);

            var mapped = result.MapErr(error => error.Length);

            Assert.IsTrue(mapped.IsOk);
            Assert.AreEqual(5, mapped.Unwrap());
        }

        [Test]
        public void MapErr_WhenMapperReturnsNull_ThrowsArgumentNullException()
        {
            var result = Result<int, string>.Err("failed");

            Assert.Throws<ArgumentNullException>(() => { result.MapErr<string>(_ => null); });
        }

        [Test]
        public void MapErr_WithNullMapper_ThrowsArgumentNullException()
        {
            var result = Result<int, string>.Err("failed");

            Assert.Throws<ArgumentNullException>(() => { result.MapErr<int>(null); });
        }

        [Test]
        public void AndThen_WhenOk_ReturnsBinderResult()
        {
            var result = Result<int, string>.Ok(5);

            var next = result.AndThen(x => Result<string, string>.Ok($"value:{x}"));

            Assert.IsTrue(next.IsOk);
            Assert.AreEqual("value:5", next.Unwrap());
        }

        [Test]
        public void AndThen_WhenErr_DoesNotCallBinderAndReturnsErr()
        {
            var called = false;
            var result = Result<int, string>.Err("failed");

            var next = result.AndThen(x =>
            {
                called = true;
                return Result<string, string>.Ok($"value:{x}");
            });

            Assert.IsTrue(next.IsErr);
            Assert.AreEqual("failed", next.UnwrapErr());
            Assert.IsFalse(called);
        }

        [Test]
        public void AndThen_WithNullBinder_ThrowsArgumentNullException()
        {
            var result = Result<int, string>.Ok(5);

            Assert.Throws<ArgumentNullException>(() => { result.AndThen<string>(null); });
        }

        [Test]
        public void OrElse_WhenOk_DoesNotCallFallbackAndReturnsOk()
        {
            var called = false;
            var result = Result<int, string>.Ok(5);

            var next = result.OrElse<int>(error =>
            {
                called = true;
                return Result<int, int>.Err(404);
            });

            Assert.IsTrue(next.IsOk);
            Assert.AreEqual(5, next.Unwrap());
            Assert.IsFalse(called);
        }

        [Test]
        public void OrElse_WhenErr_CallsFallback()
        {
            var called = false;
            var result = Result<int, string>.Err("failed");

            var next = result.OrElse<int>(error =>
            {
                called = true;
                Assert.AreEqual("failed", error);
                return Result<int, int>.Err(404);
            });

            Assert.IsTrue(next.IsErr);
            Assert.AreEqual(404, next.UnwrapErr());
            Assert.IsTrue(called);
        }

        [Test]
        public void OrElse_WithNullFallback_ThrowsArgumentNullException()
        {
            var result = Result<int, string>.Err("failed");

            Assert.Throws<ArgumentNullException>(() => { result.OrElse<int>(null); });
        }

        [Test]
        public void Match_WithReturnValue_WhenOk_CallsOk()
        {
            var result = Result<int, string>.Ok(5);

            var value = result.Match(
                ok: x => x * 2,
                err: _ => -1
            );

            Assert.AreEqual(10, value);
        }

        [Test]
        public void Match_WithReturnValue_WhenErr_CallsErr()
        {
            var result = Result<int, string>.Err("failed");

            var value = result.Match(
                ok: x => x * 2,
                err: _ => -1
            );

            Assert.AreEqual(-1, value);
        }

        [Test]
        public void Match_WithActions_WhenOk_CallsOk()
        {
            var okCalled = false;
            var errCalled = false;
            var result = Result<int, string>.Ok(5);

            result.Match(
                ok: value =>
                {
                    okCalled = true;
                    Assert.AreEqual(5, value);
                },
                err: _ => errCalled = true
            );

            Assert.IsTrue(okCalled);
            Assert.IsFalse(errCalled);
        }

        [Test]
        public void Match_WithActions_WhenErr_CallsErr()
        {
            var okCalled = false;
            var errCalled = false;
            var result = Result<int, string>.Err("failed");

            result.Match(
                ok: _ => okCalled = true,
                err: error =>
                {
                    errCalled = true;
                    Assert.AreEqual("failed", error);
                }
            );

            Assert.IsFalse(okCalled);
            Assert.IsTrue(errCalled);
        }

        [Test]
        public void Match_WithNullOk_ThrowsArgumentNullException()
        {
            var result = Result<int, string>.Ok(5);

            Assert.Throws<ArgumentNullException>(() => { result.Match(null, _ => -1); });
        }

        [Test]
        public void Match_WithNullErr_ThrowsArgumentNullException()
        {
            var result = Result<int, string>.Ok(5);

            Assert.Throws<ArgumentNullException>(() => { result.Match(x => x, null); });
        }

        [Test]
        public void IfOk_WhenOk_CallsAction()
        {
            var called = false;
            var result = Result<int, string>.Ok(5);

            result.IfOk(value =>
            {
                called = true;
                Assert.AreEqual(5, value);
            });

            Assert.IsTrue(called);
        }

        [Test]
        public void IfOk_WhenErr_DoesNotCallAction()
        {
            var called = false;
            var result = Result<int, string>.Err("failed");

            result.IfOk(_ => called = true);

            Assert.IsFalse(called);
        }

        [Test]
        public void IfErr_WhenErr_CallsAction()
        {
            var called = false;
            var result = Result<int, string>.Err("failed");

            result.IfErr(error =>
            {
                called = true;
                Assert.AreEqual("failed", error);
            });

            Assert.IsTrue(called);
        }

        [Test]
        public void IfErr_WhenOk_DoesNotCallAction()
        {
            var called = false;
            var result = Result<int, string>.Ok(5);

            result.IfErr(_ => called = true);

            Assert.IsFalse(called);
        }

        [Test]
        public void Inspect_WhenOk_CallsActionAndReturnsSameResult()
        {
            var called = false;
            var result = Result<int, string>.Ok(5);

            var inspected = result.Inspect(value =>
            {
                called = true;
                Assert.AreEqual(5, value);
            });

            Assert.IsTrue(called);
            Assert.IsTrue(inspected.IsOk);
            Assert.AreEqual(5, inspected.Unwrap());
        }

        [Test]
        public void Inspect_WhenErr_DoesNotCallActionAndReturnsErr()
        {
            var called = false;
            var result = Result<int, string>.Err("failed");

            var inspected = result.Inspect(_ => called = true);

            Assert.IsFalse(called);
            Assert.IsTrue(inspected.IsErr);
            Assert.AreEqual("failed", inspected.UnwrapErr());
        }

        [Test]
        public void InspectErr_WhenErr_CallsActionAndReturnsSameResult()
        {
            var called = false;
            var result = Result<int, string>.Err("failed");

            var inspected = result.InspectErr(error =>
            {
                called = true;
                Assert.AreEqual("failed", error);
            });

            Assert.IsTrue(called);
            Assert.IsTrue(inspected.IsErr);
            Assert.AreEqual("failed", inspected.UnwrapErr());
        }

        [Test]
        public void InspectErr_WhenOk_DoesNotCallActionAndReturnsOk()
        {
            var called = false;
            var result = Result<int, string>.Ok(5);

            var inspected = result.InspectErr(_ => called = true);

            Assert.IsFalse(called);
            Assert.IsTrue(inspected.IsOk);
            Assert.AreEqual(5, inspected.Unwrap());
        }

        [Test]
        public void OkOption_WhenOk_ReturnsSome()
        {
            var result = Result<int, string>.Ok(5);

            var option = result.Ok();

            Assert.IsTrue(option.IsSome);
            Assert.AreEqual(5, option.Unwrap());
        }

        [Test]
        public void OkOption_WhenErr_ReturnsNone()
        {
            var result = Result<int, string>.Err("failed");

            var option = result.Ok();

            Assert.IsTrue(option.IsNone);
        }

        [Test]
        public void ErrOption_WhenErr_ReturnsSome()
        {
            var result = Result<int, string>.Err("failed");

            var option = result.Err();

            Assert.IsTrue(option.IsSome);
            Assert.AreEqual("failed", option.Unwrap());
        }

        [Test]
        public void ErrOption_WhenOk_ReturnsNone()
        {
            var result = Result<int, string>.Ok(5);

            var option = result.Err();

            Assert.IsTrue(option.IsNone);
        }

        [Test]
        public void ToString_WhenOk_ReturnsOkWithValue()
        {
            var result = Result<int, string>.Ok(5);

            Assert.AreEqual("Ok(5)", result.ToString());
        }

        [Test]
        public void ToString_WhenErr_ReturnsErrWithError()
        {
            var result = Result<int, string>.Err("failed");

            Assert.AreEqual("Err(failed)", result.ToString());
        }

        [Test]
        public void ToString_WhenDefault_ReturnsDefault()
        {
            var result = default(Result<int, string>);

            Assert.AreEqual("Default", result.ToString());
        }

        [Test]
        public void UnityObject_OkWithAliveObject_ReturnsOk()
        {
            var gameObject = new GameObject("Test Object");

            try
            {
                var result = Result<GameObject, string>.Ok(gameObject);

                Assert.IsTrue(result.IsOk);
                Assert.AreEqual(gameObject, result.Unwrap());
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(gameObject);
            }
        }

        [Test]
        public void UnityObject_OkWithDestroyedObject_ThrowsArgumentNullException()
        {
            var gameObject = new GameObject("Test Object");
            UnityEngine.Object.DestroyImmediate(gameObject);

            Assert.Throws<ArgumentNullException>(() => { Result<GameObject, string>.Ok(gameObject); });
        }

        [Test]
        public void UnityObject_ErrWithDestroyedObject_ThrowsArgumentNullException()
        {
            var gameObject = new GameObject("Error Object");
            UnityEngine.Object.DestroyImmediate(gameObject);

            Assert.Throws<ArgumentNullException>(() => { Result<int, GameObject>.Err(gameObject); });
        }

        [Test]
        public void UnityObject_OkObjectDestroyedAfterCreation_ResultStaysOk()
        {
            var gameObject = new GameObject("Test Object");

            var result = Result<GameObject, string>.Ok(gameObject);

            UnityEngine.Object.DestroyImmediate(gameObject);

            Assert.IsTrue(result.IsOk);
            Assert.IsFalse(result.IsErr);
        }

        [Test]
        public void UnityObject_OkOptionAfterObjectDestroyed_ReturnsNone()
        {
            var gameObject = new GameObject("Test Object");

            var result = Result<GameObject, string>.Ok(gameObject);

            UnityEngine.Object.DestroyImmediate(gameObject);

            var option = result.Ok();

            Assert.IsTrue(option.IsNone);
        }
    }
}
