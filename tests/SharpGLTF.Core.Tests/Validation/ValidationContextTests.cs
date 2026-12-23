using System;
using System.Text.Json;

using NUnit.Framework;

using SharpGLTF.Collections;
using SharpGLTF.IO;
using SharpGLTF.Schema2;

namespace SharpGLTF.Validation
{
    public class ValidationContextTests
    {
        [Test]
        public void FormatsListChildLocationsAndExceptions()
        {
            var model = ModelRoot.CreateModel();
            var scene = model.UseScene("scene");
            var detached = new Scene();
            ValueLocation location = ".name";

            Assert.That(location.ToString(scene), Is.EqualTo("Scene[0].name"));
            Assert.That(new SchemaException(scene, "error").Message, Is.EqualTo("Scene[0] error"));
            Assert.That(location.ToString(detached), Is.EqualTo("Scene[-1].name"));
            Assert.That(new SchemaException(detached, "error").Message, Is.EqualTo("Scene error"));
            Assert.That(location.ToString(model), Is.EqualTo("ModelRoot.name"));
            Assert.That(new SchemaException(model, "error").Message, Is.EqualTo("ModelRoot error"));
            Assert.That(location.ToString(null), Is.EqualTo(".name"));
        }

        [Test]
        public void FormatsExplicitListChildIndex()
        {
            var child = new ExplicitIndexNode();
            ValueLocation location = ".name";

            Assert.That(location.ToString(child), Is.EqualTo("ExplicitIndexNode[7].name"));
            Assert.That(new SchemaException(child, "error").Message, Is.EqualTo("ExplicitIndexNode[7] error"));
        }

        private sealed class ExplicitIndexNode : JsonSerializable, IChildOfList<object>
        {
            int IChildOfList.LogicalIndex => 7;
            object IChildOfList<object>.LogicalParent => null;
            void IChildOfList<object>.SetLogicalParent(object parent, int index) => throw new NotSupportedException();
            protected override void SerializeProperties(Utf8JsonWriter writer) => throw new NotSupportedException();
            protected override void DeserializeProperty(string jsonPropertyName, ref Utf8JsonReader reader) => throw new NotSupportedException();
        }
    }
}
