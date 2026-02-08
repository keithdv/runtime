// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Collections.Generic;
using KnockOff;
using Xunit;

namespace System.ComponentModel.Tests
{
    [KnockOff<ICustomTypeDescriptor>]
    [KnockOff<EventDescriptor>]
    [KnockOff<PropertyDescriptor>]
    public partial class CustomTypeDescriptorTests
    {
        [Fact]
        public void GetAttributes_InvokeWithoutParent_ReturnsEmpty()
        {
            var descriptor = new SubCustomTypeDescriptor();
            Assert.Same(AttributeCollection.Empty, descriptor.GetAttributes());

            // Call again.
            Assert.Same(AttributeCollection.Empty, descriptor.GetAttributes());
        }

        public static IEnumerable<object[]> GetAttributes_TestData()
        {
            yield return new object[] { null };
            yield return new object[] { new AttributeCollection(new EditorBrowsableAttribute()) };
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetAttributes_TestData))]
        public void GetAttributes_InvokeWithParent_ReturnsExpected(AttributeCollection result)
        {
            var stub = new Stubs.ICustomTypeDescriptor();
            stub.Strict();
            stub.GetAttributes.Return(result).Verifiable();
            var descriptor = new SubCustomTypeDescriptor(stub);
            Assert.Same(result, descriptor.GetAttributes());
            stub.GetAttributes.Verify(Called.Once);

            // Call again.
            Assert.Same(result, descriptor.GetAttributes());
            stub.GetAttributes.Verify(Called.Exactly(2));
        }

        [Fact]
        public void GetClassName_InvokeWithoutParent_ReturnsNull()
        {
            var descriptor = new SubCustomTypeDescriptor();
            Assert.Null(descriptor.GetClassName());

            // Call again.
            Assert.Null(descriptor.GetClassName());
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [InlineData(null)]
        [InlineData("name")]
        public void GetClassName_InvokeWithParent_ReturnsExpected(string? result)
        {
            var stub = new Stubs.ICustomTypeDescriptor();
            stub.Strict();
            stub.GetClassName.Return(result).Verifiable();
            var descriptor = new SubCustomTypeDescriptor(stub);
            Assert.Same(result, descriptor.GetClassName());
            stub.GetClassName.Verify(Called.Once);

            // Call again.
            Assert.Same(result, descriptor.GetClassName());
            stub.GetClassName.Verify(Called.Exactly(2));
        }

        [Fact]
        public void GetComponentName_InvokeWithoutParent_ReturnsNull()
        {
            var descriptor = new SubCustomTypeDescriptor();
            Assert.Null(descriptor.GetComponentName());

            // Call again.
            Assert.Null(descriptor.GetComponentName());
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [InlineData(null)]
        [InlineData("name")]
        public void GetComponentName_InvokeWithParent_ReturnsExpected(string? result)
        {
            var stub = new Stubs.ICustomTypeDescriptor();
            stub.Strict();
            stub.GetComponentName.Return(result).Verifiable();
            var descriptor = new SubCustomTypeDescriptor(stub);
            Assert.Same(result, descriptor.GetComponentName());
            stub.GetComponentName.Verify(Called.Once);

            // Call again.
            Assert.Same(result, descriptor.GetComponentName());
            stub.GetComponentName.Verify(Called.Exactly(2));
        }

        [Fact]
        public void GetConverter_InvokeWithoutParent_ReturnsExpected()
        {
            var descriptor = new SubCustomTypeDescriptor();
            TypeConverter result1 = Assert.IsType<TypeConverter>(descriptor.GetConverter());
            Assert.NotNull(result1);

            // Call again.
            TypeConverter result2 = Assert.IsType<TypeConverter>(descriptor.GetConverter());
            Assert.NotSame(result1, result2);
        }

        public static IEnumerable<object[]> GetConverter_TestData()
        {
            yield return new object[] { null };
            yield return new object[] { new Int32Converter() };
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetConverter_TestData))]
        public void GetConverter_InvokeWithParent_ReturnsExpected(TypeConverter result)
        {
            var stub = new Stubs.ICustomTypeDescriptor();
            stub.Strict();
            stub.GetConverter.Return(result).Verifiable();
            var descriptor = new SubCustomTypeDescriptor(stub);
            Assert.Same(result, descriptor.GetConverter());
            stub.GetConverter.Verify(Called.Once);

            // Call again.
            Assert.Same(result, descriptor.GetConverter());
            stub.GetConverter.Verify(Called.Exactly(2));
        }

        [Fact]
        public void GetDefaultEvent_InvokeWithoutParent_ReturnsNull()
        {
            var descriptor = new SubCustomTypeDescriptor();
            Assert.Null(descriptor.GetDefaultEvent());

            // Call again.
            Assert.Null(descriptor.GetDefaultEvent());
        }

        public static IEnumerable<object[]> GetDefaultEvent_TestData()
        {
            yield return new object[] { null };
            var eventStub = new Stubs.EventDescriptor("Event", new Attribute[0]);
            yield return new object[] { eventStub.Object };
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetDefaultEvent_TestData))]
        public void GetDefaultEvent_InvokeWithParent_ReturnsExpected(EventDescriptor result)
        {
            var stub = new Stubs.ICustomTypeDescriptor();
            stub.Strict();
            stub.GetDefaultEvent.Return(result).Verifiable();
            var descriptor = new SubCustomTypeDescriptor(stub);
            Assert.Same(result, descriptor.GetDefaultEvent());
            stub.GetDefaultEvent.Verify(Called.Once);

            // Call again.
            Assert.Same(result, descriptor.GetDefaultEvent());
            stub.GetDefaultEvent.Verify(Called.Exactly(2));
        }

        [Fact]
        public void GetDefaultProperty_InvokeWithoutParent_ReturnsNull()
        {
            var descriptor = new SubCustomTypeDescriptor();
            Assert.Null(descriptor.GetDefaultProperty());

            // Call again.
            Assert.Null(descriptor.GetDefaultProperty());
        }

        public static IEnumerable<object[]> GetDefaultProperty_TestData()
        {
            yield return new object[] { null };
            var propertyStub = new Stubs.PropertyDescriptor("Property", new Attribute[0]);
            yield return new object[] { propertyStub.Object };
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetDefaultProperty_TestData))]
        public void GetDefaultProperty_InvokeWithParent_ReturnsExpected(PropertyDescriptor result)
        {
            var stub = new Stubs.ICustomTypeDescriptor();
            stub.Strict();
            stub.GetDefaultProperty.Return(result).Verifiable();
            var descriptor = new SubCustomTypeDescriptor(stub);
            Assert.Same(result, descriptor.GetDefaultProperty());
            stub.GetDefaultProperty.Verify(Called.Once);

            // Call again.
            Assert.Same(result, descriptor.GetDefaultProperty());
            stub.GetDefaultProperty.Verify(Called.Exactly(2));
        }

        [Theory]
        [InlineData(null)]
        [InlineData(typeof(int))]
        public void GetEditor_InvokeWithoutParent_ReturnsNull(Type? editorBaseType)
        {
            var descriptor = new SubCustomTypeDescriptor();
            Assert.Null(descriptor.GetEditor(editorBaseType));

            // Call again.
            Assert.Null(descriptor.GetEditor(editorBaseType));
        }

        public static IEnumerable<object[]> GetEditor_TestData()
        {
            foreach (Type result in new Type[] { null, typeof(int) })
            {
                yield return new object[] { null, result };
                yield return new object[] { typeof(object), result };
            }
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetEditor_TestData))]
        public void GetEditor_InvokeWithParent_ReturnsExpected(Type editorBaseType, Type result)
        {
            var stub = new Stubs.ICustomTypeDescriptor();
            stub.Strict();
            stub.GetEditor.When(editorBaseType).Return(result).Verifiable();
            var descriptor = new SubCustomTypeDescriptor(stub);
            Assert.Same(result, descriptor.GetEditor(editorBaseType));
            stub.GetEditor.Verify(Called.Once);

            // Call again.
            Assert.Same(result, descriptor.GetEditor(editorBaseType));
            stub.GetEditor.Verify(Called.Exactly(2));
        }

        [Fact]
        public void GetEvents_InvokeWithoutParent_ReturnsEmpty()
        {
            var descriptor = new SubCustomTypeDescriptor();
            Assert.Same(EventDescriptorCollection.Empty, descriptor.GetEvents());

            // Call again.
            Assert.Same(EventDescriptorCollection.Empty, descriptor.GetEvents());
        }

        public static IEnumerable<object[]> GetEvents_WithParent_TestData()
        {
            yield return new object[] { null };
            yield return new object[] { new EventDescriptorCollection(new EventDescriptor[] { null }) };
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetEvents_WithParent_TestData))]
        public void GetEvents_InvokeWithParent_ReturnsExpected(EventDescriptorCollection result)
        {
            var stub = new Stubs.ICustomTypeDescriptor();
            stub.Strict();
            var tracking = stub.GetEvents.Return(() => result).Verifiable();
            var descriptor = new SubCustomTypeDescriptor(stub);
            Assert.Same(result, descriptor.GetEvents());
            tracking.Verify(Called.Once);

            // Call again.
            Assert.Same(result, descriptor.GetEvents());
            tracking.Verify(Called.Exactly(2));
        }

        public static IEnumerable<object[]> GetEvents_AttributesWithoutParent_TestData()
        {
            yield return new object[] { null };
            yield return new object[] { new Attribute[] { new EditorBrowsableAttribute() } };
        }

        [Theory]
        [MemberData(nameof(GetEvents_AttributesWithoutParent_TestData))]
        public void GetEvents_InvokeAttributesWithoutParent_ReturnsEmpty(Attribute[] attributes)
        {
            var descriptor = new SubCustomTypeDescriptor();
            Assert.Same(EventDescriptorCollection.Empty, descriptor.GetEvents(attributes));

            // Call again.
            Assert.Same(EventDescriptorCollection.Empty, descriptor.GetEvents(attributes));
        }

        public static IEnumerable<object[]> GetEvents_AttributesWithParent_TestData()
        {
            foreach (EventDescriptorCollection result in new EventDescriptorCollection[] { null, new EventDescriptorCollection(new EventDescriptor[] { null }) })
            {
                yield return new object[] { null, result };
                yield return new object[] { new Attribute[] { new EditorBrowsableAttribute() }, result };
            }
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetEvents_AttributesWithParent_TestData))]
        public void GetEvents_InvokeAttributesWithParent_ReturnsExpected(Attribute[] attributes, EventDescriptorCollection result)
        {
            var stub = new Stubs.ICustomTypeDescriptor();
            stub.Strict();
            var tracking = stub.GetEvents.Return((Attribute[] attrs) => result).Verifiable();
            var descriptor = new SubCustomTypeDescriptor(stub);
            Assert.Same(result, descriptor.GetEvents(attributes));
            tracking.Verify(Called.Once);

            // Call again.
            Assert.Same(result, descriptor.GetEvents(attributes));
            tracking.Verify(Called.Exactly(2));
        }

        [Fact]
        public void GetProperties_InvokeWithoutParent_ReturnsEmpty()
        {
            var descriptor = new SubCustomTypeDescriptor();
            Assert.Same(PropertyDescriptorCollection.Empty, descriptor.GetProperties());

            // Call again.
            Assert.Same(PropertyDescriptorCollection.Empty, descriptor.GetProperties());
        }

        public static IEnumerable<object[]> GetProperties_WithParent_TestData()
        {
            yield return new object[] { null };
            yield return new object[] { new PropertyDescriptorCollection(new PropertyDescriptor[] { null }) };
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetProperties_WithParent_TestData))]
        public void GetProperties_InvokeWithParent_ReturnsExpected(PropertyDescriptorCollection result)
        {
            var stub = new Stubs.ICustomTypeDescriptor();
            stub.Strict();
            var tracking = stub.GetProperties.Return(() => result).Verifiable();
            var descriptor = new SubCustomTypeDescriptor(stub);
            Assert.Same(result, descriptor.GetProperties());
            tracking.Verify(Called.Once);

            // Call again.
            Assert.Same(result, descriptor.GetProperties());
            tracking.Verify(Called.Exactly(2));
        }

        public static IEnumerable<object[]> GetProperties_AttributesWithoutParent_TestData()
        {
            yield return new object[] { null };
            yield return new object[] { new Attribute[] { new EditorBrowsableAttribute() } };
        }

        [Theory]
        [MemberData(nameof(GetProperties_AttributesWithoutParent_TestData))]
        public void GetProperties_InvokeAttributesWithoutParent_ReturnsEmpty(Attribute[] attributes)
        {
            var descriptor = new SubCustomTypeDescriptor();
            Assert.Same(PropertyDescriptorCollection.Empty, descriptor.GetProperties(attributes));

            // Call again.
            Assert.Same(PropertyDescriptorCollection.Empty, descriptor.GetProperties(attributes));
        }

        public static IEnumerable<object[]> GetProperties_AttributesWithParent_TestData()
        {
            foreach (PropertyDescriptorCollection result in new PropertyDescriptorCollection[] { null, new PropertyDescriptorCollection(new PropertyDescriptor[] { null }) })
            {
                yield return new object[] { null, result };
                yield return new object[] { new Attribute[] { new EditorBrowsableAttribute() }, result };
            }
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetProperties_AttributesWithParent_TestData))]
        public void GetProperties_InvokeAttributesWithParent_ReturnsExpected(Attribute[] attributes, PropertyDescriptorCollection result)
        {
            var stub = new Stubs.ICustomTypeDescriptor();
            stub.Strict();
            var tracking = stub.GetProperties.Return((Attribute[] attrs) => result).Verifiable();
            var descriptor = new SubCustomTypeDescriptor(stub);
            Assert.Same(result, descriptor.GetProperties(attributes));
            tracking.Verify(Called.Once);

            // Call again.
            Assert.Same(result, descriptor.GetProperties(attributes));
            tracking.Verify(Called.Exactly(2));
        }

        public static IEnumerable<object[]> GetPropertyOwner_WithoutParent_TestData()
        {
            yield return new object[] { null };
            var propertyStub = new Stubs.PropertyDescriptor("Name", new Attribute[0]);
            yield return new object[] { propertyStub.Object };
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetPropertyOwner_WithoutParent_TestData))]
        public void GetPropertyOwner_InvokeWithoutParent_ReturnsNull(PropertyDescriptor pd)
        {
            var descriptor = new SubCustomTypeDescriptor();
            Assert.Null(descriptor.GetPropertyOwner(pd));

            // Call again.
            Assert.Null(descriptor.GetPropertyOwner(pd));
        }

        public static IEnumerable<object[]> GetPropertyOwner_WithParent_TestData()
        {
            foreach (object result in new object[] { null, new object() })
            {
                yield return new object[] { null, result };
                var propertyStub = new Stubs.PropertyDescriptor("Name", new Attribute[0]);
                yield return new object[] { propertyStub.Object, result };
            }
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetPropertyOwner_WithParent_TestData))]
        public void GetPropertyOwner_InvokeWithParent_ReturnsExpected(PropertyDescriptor pd, object result)
        {
            var stub = new Stubs.ICustomTypeDescriptor();
            stub.Strict();
            stub.GetPropertyOwner.When(pd).Return(result).Verifiable();
            var descriptor = new SubCustomTypeDescriptor(stub);
            Assert.Same(result, descriptor.GetPropertyOwner(pd));
            stub.GetPropertyOwner.Verify(Called.Once);

            // Call again.
            Assert.Same(result, descriptor.GetPropertyOwner(pd));
            stub.GetPropertyOwner.Verify(Called.Exactly(2));
        }

        private class SubCustomTypeDescriptor : CustomTypeDescriptor
        {
            public SubCustomTypeDescriptor() : base()
            {
            }

            public SubCustomTypeDescriptor(ICustomTypeDescriptor parent) : base(parent)
            {
            }
        }
    }
}
