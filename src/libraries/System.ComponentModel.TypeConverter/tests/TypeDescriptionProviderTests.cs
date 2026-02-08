// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Collections;
using System.Collections.Generic;
using KnockOff;
using Xunit;

namespace System.ComponentModel.Tests
{
    [KnockOff<IServiceProvider>]
    [KnockOff<ICustomTypeDescriptor>]
    [KnockOff<ISite>]
    [KnockOff<IExtenderProvider>]
    [KnockOff<TypeDescriptionProvider>]
    public partial class TypeDescriptionProviderTests
    {
        public static IEnumerable<object[]> CreateInstance_WithoutParent_TestData()
        {
            yield return new object[] { null };
            var stub = new Stubs.IServiceProvider();
            stub.Strict();
            yield return new object[] { (IServiceProvider)stub };
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(CreateInstance_WithoutParent_TestData))]
        public void CreateInstance_InvokeWithoutParent_ReturnsExpected(IServiceProvider serviceProvider)
        {
            var provider = new SubTypeDescriptionProvider();
            Assert.Equal("aa", provider.CreateInstance(serviceProvider, typeof(string), new Type[] { typeof(char), typeof(int) }, new object[] { 'a', 2 }));

            // Call again.
            Assert.Equal("aa", provider.CreateInstance(serviceProvider, typeof(string), new Type[] { typeof(char), typeof(int) }, new object[] { 'a', 2 }));
        }

        public static IEnumerable<object[]> CreateInstance_WithParent_TestData()
        {
            foreach (object result in new object[] { null, new object() })
            {
                yield return new object[] { null, null, null, null, result };
                var stub = new Stubs.IServiceProvider();
                stub.Strict();
                yield return new object[] { (IServiceProvider)stub, typeof(string), new Type[] { typeof(char), typeof(int) }, new object[] { 'a', 2 }, result };
            }
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(CreateInstance_WithParent_TestData))]
        public void CreateInstance_InvokeWithParent_ReturnsExpected(IServiceProvider serviceProvider, Type objectType, Type[] argTypes, object[] args, object result)
        {
            var parentStub = new Stubs.TypeDescriptionProvider();
            parentStub.Strict();
            parentStub.CreateInstance.When(serviceProvider, objectType, argTypes, args).Return(result).Verifiable();
            var provider = new SubTypeDescriptionProvider(parentStub.Object);
            Assert.Same(result, provider.CreateInstance(serviceProvider, objectType, argTypes, args));
            parentStub.CreateInstance.Verify(Called.Once);

            // Call again.
            Assert.Same(result, provider.CreateInstance(serviceProvider, objectType, argTypes, args));
            parentStub.CreateInstance.Verify(Called.Exactly(2));
        }

        [Fact]
        public void CreateInstance_NullObjectType_ThrowsArgumentNullException()
        {
            var provider = new SubTypeDescriptionProvider();
            AssertExtensions.Throws<ArgumentNullException>("objectType", () => provider.CreateInstance(null, null, null, null));
        }

        public static IEnumerable<object[]> GetCache_WithoutParent_TestData()
        {
            yield return new object[] { null };
            yield return new object[] { new object() };
        }

        [Theory]
        [MemberData(nameof(GetCache_WithoutParent_TestData))]
        public void GetCache_InvokeWithoutParent_ReturnsNull(object instance)
        {
            var provider = new SubTypeDescriptionProvider();
            Assert.Null(provider.GetCache(instance));

            // Call again.
            Assert.Null(provider.GetCache(instance));
        }

        public static IEnumerable<object[]> GetCache_WithParent_TestData()
        {
            foreach (IDictionary result in new IDictionary[] { null, new Dictionary<int, string>() })
            {
                yield return new object[] { null, result };
                yield return new object[] { new object(), result };
            }
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetCache_WithParent_TestData))]
        public void GetCache_InvokeWithParent_ReturnsExpected(object instance, IDictionary result)
        {
            var parentStub = new Stubs.TypeDescriptionProvider();
            parentStub.Strict();
            parentStub.GetCache.When(instance).Return(result).Verifiable();
            var provider = new SubTypeDescriptionProvider(parentStub.Object);
            Assert.Same(result, provider.GetCache(instance));
            parentStub.GetCache.Verify(Called.Once);

            // Call again.
            Assert.Same(result, provider.GetCache(instance));
            parentStub.GetCache.Verify(Called.Exactly(2));
        }

        public static IEnumerable<object[]> GetExtendedTypeDescriptor_WithoutParent_TestData()
        {
            yield return new object[] { null };
            yield return new object[] { new object() };
        }

        [Theory]
        [MemberData(nameof(GetExtendedTypeDescriptor_WithoutParent_TestData))]
        public void GetExtendedTypeDescriptor_InvokeWithoutParent_ReturnsExpected(object instance)
        {
            var provider = new SubTypeDescriptionProvider();
            CustomTypeDescriptor result1 = Assert.IsAssignableFrom<CustomTypeDescriptor>(provider.GetExtendedTypeDescriptor(instance));
            Assert.Empty(result1.GetProperties());

            // Call again.
            CustomTypeDescriptor result2 = Assert.IsAssignableFrom<CustomTypeDescriptor>(provider.GetExtendedTypeDescriptor(instance));
            Assert.Same(result1, result2);
        }

        public static IEnumerable<object[]> GetExtendedTypeDescriptor_WithParent_TestData()
        {
            foreach (ICustomTypeDescriptor result in new ICustomTypeDescriptor[] { null, new Stubs.ICustomTypeDescriptor().Strict().Object })
            {
                yield return new object[] { null, result };
                yield return new object[] { new object(), result };
            }
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetExtendedTypeDescriptor_WithParent_TestData))]
        public void GetExtendedTypeDescriptor_InvokeWithParent_ReturnsExpected(object instance, ICustomTypeDescriptor result)
        {
            var parentStub = new Stubs.TypeDescriptionProvider();
            parentStub.Strict();
            parentStub.GetExtendedTypeDescriptor.When(instance).Return(result).Verifiable();
            var provider = new SubTypeDescriptionProvider(parentStub.Object);
            Assert.Same(result, provider.GetExtendedTypeDescriptor(instance));
            parentStub.GetExtendedTypeDescriptor.Verify(Called.Once);

            // Call again.
            Assert.Same(result, provider.GetExtendedTypeDescriptor(instance));
            parentStub.GetExtendedTypeDescriptor.Verify(Called.Exactly(2));
        }

        [Fact]
        public void GetExtenderProviders_InvokeWithoutParent_ReturnsEmpty()
        {
            var provider = new SubTypeDescriptionProvider();
            Assert.Empty(provider.GetExtenderProviders(new object()));

            // Call again.
            Assert.Empty(provider.GetExtenderProviders(new object()));
        }

        public static IEnumerable<object[]> GetExtenderProviders_WithParent_TestData()
        {
            foreach (IExtenderProvider[] result in new IExtenderProvider[][] { null, new IExtenderProvider[] { new Stubs.IExtenderProvider().Strict().Object } })
            {
                yield return new object[] { null, result };
                yield return new object[] { new object(), result };
            }
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetExtenderProviders_WithParent_TestData))]
        public void GetExtenderProviders_InvokeWithParent_ReturnsExpected(object instance, IExtenderProvider[] result)
        {
            var parentStub = new Stubs.TypeDescriptionProvider();
            parentStub.Strict();
            parentStub.GetExtenderProviders.When(instance).Return(result).Verifiable();
            var provider = new SubTypeDescriptionProvider(parentStub.Object);
            Assert.Same(result, provider.GetExtenderProviders(instance));
            parentStub.GetExtenderProviders.Verify(Called.Once);

            // Call again.
            Assert.Same(result, provider.GetExtenderProviders(instance));
            parentStub.GetExtenderProviders.Verify(Called.Exactly(2));
        }

        [Fact]
        public void GetExtenderProviders_NullInstance_ThrowsArgumentNullException()
        {
            var provider = new SubTypeDescriptionProvider();
            AssertExtensions.Throws<ArgumentNullException>("instance", () => provider.GetExtenderProviders(null));
        }

        public static IEnumerable<object[]> GetFullComponentName_WithoutParent_TestData()
        {
            yield return new object[] { new object() };
            yield return new object[] { new Component() };

            var siteStub = new Stubs.ISite();
            siteStub.Strict();
            siteStub.Container.Get((IContainer)null);
            siteStub.Name.Get("name");
            yield return new object[] { new Component { Site = siteStub.Object } };
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetFullComponentName_WithoutParent_TestData))]
        public void GetFullComponentName_InvokeWithoutParent_ReturnsNull(object component)
        {
            var provider = new SubTypeDescriptionProvider();
            Assert.Null(provider.GetFullComponentName(component));

            // Call again.
            Assert.Null(provider.GetFullComponentName(component));
        }

        public static IEnumerable<object[]> GetFullComponentName_InvokeWithCustomTypeDescriptor_TestData()
        {
            foreach (string result in new string[] { null, "name" })
            {
                yield return new object[] { new object(), result };
                yield return new object[] { new Component(), result };

                var siteStub = new Stubs.ISite();
                siteStub.Strict();
                siteStub.Container.Get((IContainer)null);
                siteStub.Name.Get("name");
                yield return new object[] { new Component { Site = siteStub.Object }, result };
            }
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetFullComponentName_InvokeWithCustomTypeDescriptor_TestData))]
        public void GetFullComponentName_InvokeWithCustomTypeDescriptor_ReturnsExpected(object component, string result)
        {
            var descriptorStub = new Stubs.ICustomTypeDescriptor();
            descriptorStub.Strict();
            descriptorStub.GetComponentName.Return(result).Verifiable();
            var providerStub = new Stubs.TypeDescriptionProvider();
            providerStub.GetTypeDescriptor.When(component.GetType(), component).Return(descriptorStub.Object).Verifiable();
            TypeDescriptionProvider provider = providerStub.Object;
            Assert.Same(result, provider.GetFullComponentName(component));
            providerStub.GetTypeDescriptor.Verify(Called.Once);
            descriptorStub.GetComponentName.Verify(Called.Once);

            // Call again.
            Assert.Same(result, provider.GetFullComponentName(component));
            providerStub.GetTypeDescriptor.Verify(Called.Exactly(2));
            descriptorStub.GetComponentName.Verify(Called.Exactly(2));
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetFullComponentName_WithoutParent_TestData))]
        public void GetFullComponentName_InvokeWithNullTypeDescriptor_ReturnsExpected(object component)
        {
            var providerStub = new Stubs.TypeDescriptionProvider();
            providerStub.GetTypeDescriptor.When(component.GetType(), component).Return((ICustomTypeDescriptor)null).Verifiable();
            TypeDescriptionProvider provider = providerStub.Object;
            Assert.Null(provider.GetFullComponentName(component));
            providerStub.GetTypeDescriptor.Verify(Called.Once);

            // Call again.
            Assert.Null(provider.GetFullComponentName(component));
            providerStub.GetTypeDescriptor.Verify(Called.Exactly(2));
        }

        public static IEnumerable<object[]> GetFullComponentName_WithParent_TestData()
        {
            foreach (string result in new string[] { null, "name" })
            {
                yield return new object[] { null, result };
                yield return new object[] { new object(), result };
            }
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetFullComponentName_WithParent_TestData))]
        public void GetFullComponentName_InvokeWithParent_ReturnsExpected(object component, string result)
        {
            var parentStub = new Stubs.TypeDescriptionProvider();
            parentStub.Strict();
            parentStub.GetFullComponentName.When(component).Return(result).Verifiable();
            var provider = new SubTypeDescriptionProvider(parentStub.Object);
            Assert.Same(result, provider.GetFullComponentName(component));
            parentStub.GetFullComponentName.Verify(Called.Once);

            // Call again.
            Assert.Same(result, provider.GetFullComponentName(component));
            parentStub.GetFullComponentName.Verify(Called.Exactly(2));
        }

        [Fact]
        public void GetFullComponentName_NullComponent_ReturnsNull()
        {
            var provider = new SubTypeDescriptionProvider();
            AssertExtensions.Throws<ArgumentNullException>("instance", () => provider.GetFullComponentName(null));
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [InlineData(null)]
        [InlineData(typeof(int))]
        public void GetReflectionType_InvokeTypeWithoutParent_ReturnsExpected(Type? objectType)
        {
            var provider = new SubTypeDescriptionProvider();
            Assert.Same(objectType, provider.GetReflectionType(objectType));

            // Call again.
            Assert.Same(objectType, provider.GetReflectionType(objectType));
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [InlineData(null)]
        [InlineData(typeof(int))]
        public void GetReflectionType_InvokeTypeWithoutParent_CallsTypeObjectOverload_ByType(Type? objectType)
        {
            var providerStub = new Stubs.TypeDescriptionProvider();
            TypeDescriptionProvider provider = providerStub.Object;
            Assert.Same(objectType, provider.GetReflectionType(objectType));
            providerStub.GetReflectionType.Verify(Called.Once);

            // Call again.
            Assert.Same(objectType, provider.GetReflectionType(objectType));
            providerStub.GetReflectionType.Verify(Called.Exactly(2));
        }

        public static IEnumerable<object[]> GetReflectionType_TypeWithParent_TestData()
        {
            foreach (Type result in new Type[] { null, typeof(object) })
            {
                yield return new object[] { null, result };
                yield return new object[] { typeof(object), result };
            }
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetReflectionType_TypeWithParent_TestData))]
        public void GetReflectionType_InvokeTypeWithParent_ReturnsExpected(Type objectType, Type result)
        {
            var parentStub = new Stubs.TypeDescriptionProvider();
            parentStub.Strict();
            parentStub.GetReflectionType.When(objectType, null).Return(result).Verifiable();
            var provider = new SubTypeDescriptionProvider(parentStub.Object);
            Assert.Same(result, provider.GetReflectionType(objectType));
            parentStub.GetReflectionType.Verify(Called.Once);

            // Call again.
            Assert.Same(result, provider.GetReflectionType(objectType));
            parentStub.GetReflectionType.Verify(Called.Exactly(2));
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [InlineData(1, typeof(int))]
        public void GetReflectionType_InvokeObjectWithoutParent_ReturnsExpected(object instance, Type expected)
        {
            var provider = new SubTypeDescriptionProvider();
            Assert.Same(expected, provider.GetReflectionType(instance));

            // Call again.
            Assert.Same(expected, provider.GetReflectionType(instance));
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [InlineData(1, typeof(int))]
        public void GetReflectionType_InvokeTypeWithoutParent_CallsTypeObjectOverload_ByObjectAndType(object instance, Type expected)
        {
            var providerStub = new Stubs.TypeDescriptionProvider();
            TypeDescriptionProvider provider = providerStub.Object;
            Assert.Same(expected, provider.GetReflectionType(instance));
            providerStub.GetReflectionType.Verify(Called.Once);

            // Call again.
            Assert.Same(expected, provider.GetReflectionType(instance));
            providerStub.GetReflectionType.Verify(Called.Exactly(2));
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [InlineData(1, null)]
        [InlineData(1, typeof(object))]
        public void GetReflectionType_InvokeObjectWithParent_ReturnsExpected(object instance, Type? result)
        {
            var parentStub = new Stubs.TypeDescriptionProvider();
            parentStub.Strict();
            parentStub.GetReflectionType.When(instance.GetType(), instance).Return(result).Verifiable();
            var provider = new SubTypeDescriptionProvider(parentStub.Object);
            Assert.Same(result, provider.GetReflectionType(instance));
            parentStub.GetReflectionType.Verify(Called.Once);

            // Call again.
            Assert.Same(result, provider.GetReflectionType(instance));
            parentStub.GetReflectionType.Verify(Called.Exactly(2));
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [InlineData(null, null)]
        [InlineData(null, 1)]
        [InlineData(typeof(object), null)]
        [InlineData(typeof(object), 1)]
        public void GetReflectionType_InvokeTypeObjectWithoutParent_ReturnsExpected(Type? objectType, object? instance)
        {
            var provider = new SubTypeDescriptionProvider();
            Assert.Same(objectType, provider.GetReflectionType(objectType, instance));

            // Call again.
            Assert.Same(objectType, provider.GetReflectionType(objectType, instance));
        }

        public static IEnumerable<object[]> GetReflectionType_TypeObjectWithParent_TestData()
        {
            foreach (Type result in new Type[] { null, typeof(object) })
            {
                yield return new object[] { null, null, result };
                yield return new object[] { typeof(int), null, result };
                yield return new object[] { null, 1, result };
                yield return new object[] { typeof(int), 1, result };
            }
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetReflectionType_TypeObjectWithParent_TestData))]
        public void GetReflectionType_InvokeTypeObjectWithParent_ReturnsExpected(Type? objectType, object? instance, Type? result)
        {
            var parentStub = new Stubs.TypeDescriptionProvider();
            parentStub.Strict();
            parentStub.GetReflectionType.When(objectType, instance).Return(result).Verifiable();
            var provider = new SubTypeDescriptionProvider(parentStub.Object);
            Assert.Same(result, provider.GetReflectionType(objectType, instance));
            parentStub.GetReflectionType.Verify(Called.Once);

            // Call again.
            Assert.Same(result, provider.GetReflectionType(objectType, instance));
            parentStub.GetReflectionType.Verify(Called.Exactly(2));
        }

        [Fact]
        public void GetReflectionType_NullInstance_ThrowsArgumentNullException()
        {
            var provider = new SubTypeDescriptionProvider();
            AssertExtensions.Throws<ArgumentNullException>("instance", () => provider.GetReflectionType((object)null));
        }

        // KnockOff uses source generation, which works on all workloads
        [Fact]
        public void GetReflectionType_NullInstanceWithParent_ThrowsArgumentNullException()
        {
            var parentStub = new Stubs.TypeDescriptionProvider();
            parentStub.Strict();
            var provider = new SubTypeDescriptionProvider(parentStub.Object);
            AssertExtensions.Throws<ArgumentNullException>("instance", () => provider.GetReflectionType((object)null));
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [InlineData(typeof(int))]
        [InlineData(typeof(TypeDescriptionProviderTests))]
        public void GetRuntimeType_InvokeWithoutParentSystemDefinedType_ReturnsSame(Type reflectionType)
        {
            var provider = new SubTypeDescriptionProvider();
            Assert.Same(reflectionType, provider.GetRuntimeType(reflectionType));

            // Call again.
            Assert.Same(reflectionType, provider.GetRuntimeType(reflectionType));
        }

        public static IEnumerable<object[]> GetRuntimeType_WithParent_TestData()
        {
            foreach (Type result in new Type[] { null, typeof(int) })
            {
                yield return new object[] { null, result };
                yield return new object[] { typeof(object), result };
            }
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetRuntimeType_WithParent_TestData))]
        public void GetRuntimeType_InvokeWithParent_ReturnsExpected(Type reflectionType, Type result)
        {
            var parentStub = new Stubs.TypeDescriptionProvider();
            parentStub.Strict();
            parentStub.GetRuntimeType.When(reflectionType).Return(result).Verifiable();
            var provider = new SubTypeDescriptionProvider(parentStub.Object);
            Assert.Same(result, provider.GetRuntimeType(reflectionType));
            parentStub.GetRuntimeType.Verify(Called.Once);

            // Call again.
            Assert.Same(result, provider.GetRuntimeType(reflectionType));
            parentStub.GetRuntimeType.Verify(Called.Exactly(2));
        }

        [Fact]
        public void GetRuntimeType_NullReflectionType_ThrowsArgumentNullException()
        {
            var provider = new SubTypeDescriptionProvider();
            AssertExtensions.Throws<ArgumentNullException>("reflectionType", () => provider.GetRuntimeType(null));
        }


        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [InlineData(null)]
        [InlineData(typeof(int))]
        public void GetTypeDescriptor_InvokeTypeWithoutParent_ReturnsExpected(Type? objectType)
        {
            var provider = new SubTypeDescriptionProvider();
            CustomTypeDescriptor result1 = Assert.IsAssignableFrom<CustomTypeDescriptor>(provider.GetTypeDescriptor(objectType));
            Assert.Empty(result1.GetProperties());

            // Call again.
            CustomTypeDescriptor result2 = Assert.IsAssignableFrom<CustomTypeDescriptor>(provider.GetTypeDescriptor(objectType));
            Assert.Same(result1, result2);
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [InlineData(null)]
        [InlineData(typeof(int))]
        public void GetTypeDescriptor_InvokeTypeWithoutParent_CallsTypeObjectOverload_Type(Type? objectType)
        {
            var providerStub = new Stubs.TypeDescriptionProvider();
            TypeDescriptionProvider provider = providerStub.Object;
            CustomTypeDescriptor result1 = Assert.IsAssignableFrom<CustomTypeDescriptor>(provider.GetTypeDescriptor(objectType));
            Assert.Empty(result1.GetProperties());
            providerStub.GetTypeDescriptor.Verify(Called.Once);

            // Call again.
            CustomTypeDescriptor result2 = Assert.IsAssignableFrom<CustomTypeDescriptor>(provider.GetTypeDescriptor(objectType));
            Assert.Same(result1, result2);
            providerStub.GetTypeDescriptor.Verify(Called.Exactly(2));
        }

        public static IEnumerable<object[]> GetTypeDescriptor_TypeWithParent_TestData()
        {
            foreach (ICustomTypeDescriptor result in new ICustomTypeDescriptor[] { null, new Stubs.ICustomTypeDescriptor().Strict().Object })
            {
                yield return new object[] { null, result };
                yield return new object[] { typeof(object), result };
            }
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetTypeDescriptor_TypeWithParent_TestData))]
        public void GetTypeDescriptor_InvokeTypeWithParent_ReturnsExpected(Type objectType, ICustomTypeDescriptor result)
        {
            var parentStub = new Stubs.TypeDescriptionProvider();
            parentStub.Strict();
            parentStub.GetTypeDescriptor.When(objectType, null).Return(result).Verifiable();
            var provider = new SubTypeDescriptionProvider(parentStub.Object);
            Assert.Same(result, provider.GetTypeDescriptor(objectType));
            parentStub.GetTypeDescriptor.Verify(Called.Once);

            // Call again.
            Assert.Same(result, provider.GetTypeDescriptor(objectType));
            parentStub.GetTypeDescriptor.Verify(Called.Exactly(2));
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [InlineData(1)]
        public void GetTypeDescriptor_InvokeObjectWithoutParent_ReturnsExpected(object instance)
        {
            var provider = new SubTypeDescriptionProvider();
            CustomTypeDescriptor result1 = Assert.IsAssignableFrom<CustomTypeDescriptor>(provider.GetTypeDescriptor(instance));
            Assert.Empty(result1.GetProperties());

            // Call again.
            CustomTypeDescriptor result2 = Assert.IsAssignableFrom<CustomTypeDescriptor>(provider.GetTypeDescriptor(instance));
            Assert.Same(result1, result2);
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [InlineData(1)]
        public void GetTypeDescriptor_InvokeTypeWithoutParent_CallsTypeObjectOverload_Object(object instance)
        {
            var providerStub = new Stubs.TypeDescriptionProvider();
            TypeDescriptionProvider provider = providerStub.Object;
            CustomTypeDescriptor result1 = Assert.IsAssignableFrom<CustomTypeDescriptor>(provider.GetTypeDescriptor(instance));
            Assert.Empty(result1.GetProperties());
            providerStub.GetTypeDescriptor.Verify(Called.Once);

            // Call again.
            CustomTypeDescriptor result2 = Assert.IsAssignableFrom<CustomTypeDescriptor>(provider.GetTypeDescriptor(instance));
            Assert.Same(result1, result2);
            providerStub.GetTypeDescriptor.Verify(Called.Exactly(2));
        }

        public static IEnumerable<object[]> GetTypeDescriptor_ObjectWithParent_TestData()
        {
            foreach (ICustomTypeDescriptor result in new ICustomTypeDescriptor[] { null, new Stubs.ICustomTypeDescriptor().Strict().Object })
            {
                yield return new object[] { 1, result };
            }
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetTypeDescriptor_ObjectWithParent_TestData))]
        public void GetTypeDescriptor_InvokeObjectWithParent_ReturnsExpected(object instance, ICustomTypeDescriptor result)
        {
            var parentStub = new Stubs.TypeDescriptionProvider();
            parentStub.Strict();
            parentStub.GetTypeDescriptor.When(instance.GetType(), instance).Return(result).Verifiable();
            var provider = new SubTypeDescriptionProvider(parentStub.Object);
            Assert.Same(result, provider.GetTypeDescriptor(instance));
            parentStub.GetTypeDescriptor.Verify(Called.Once);

            // Call again.
            Assert.Same(result, provider.GetTypeDescriptor(instance));
            parentStub.GetTypeDescriptor.Verify(Called.Exactly(2));
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [InlineData(null, null)]
        [InlineData(null, 1)]
        [InlineData(typeof(object), null)]
        [InlineData(typeof(object), 1)]
        public void GetTypeDescriptor_InvokeTypeObjectWithoutParent_ReturnsExpected(Type? objectType, object? instance)
        {
            var provider = new SubTypeDescriptionProvider();
            CustomTypeDescriptor result1 = Assert.IsAssignableFrom<CustomTypeDescriptor>(provider.GetTypeDescriptor(objectType, instance));
            Assert.Empty(result1.GetProperties());

            // Call again.
            CustomTypeDescriptor result2 = Assert.IsAssignableFrom<CustomTypeDescriptor>(provider.GetTypeDescriptor(objectType, instance));
            Assert.Same(result1, result2);
        }

        public static IEnumerable<object[]> GetTypeDescriptor_TypeObjectWithParent_TestData()
        {
            foreach (ICustomTypeDescriptor result in new ICustomTypeDescriptor[] { null, new Stubs.ICustomTypeDescriptor().Strict().Object })
            {
                yield return new object[] { null, null, result };
                yield return new object[] { typeof(int), null, result };
                yield return new object[] { null, 1, result };
                yield return new object[] { typeof(int), 1, result };
            }
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [MemberData(nameof(GetTypeDescriptor_TypeObjectWithParent_TestData))]
        public void GetTypeDescriptor_InvokeTypeObjectWithParent_ReturnsExpected(Type objectType, object instance, ICustomTypeDescriptor result)
        {
            var parentStub = new Stubs.TypeDescriptionProvider();
            parentStub.Strict();
            parentStub.GetTypeDescriptor.When(objectType, instance).Return(result).Verifiable();
            var provider = new SubTypeDescriptionProvider(parentStub.Object);
            Assert.Same(result, provider.GetTypeDescriptor(objectType, instance));
            parentStub.GetTypeDescriptor.Verify(Called.Once);

            // Call again.
            Assert.Same(result, provider.GetTypeDescriptor(objectType, instance));
            parentStub.GetTypeDescriptor.Verify(Called.Exactly(2));
        }

        [Fact]
        public void GetTypeDescriptor_NullInstance_ThrowsArgumentNullException()
        {
            var provider = new SubTypeDescriptionProvider();
            AssertExtensions.Throws<ArgumentNullException>("instance", () => provider.GetTypeDescriptor((object)null));
        }

        // KnockOff uses source generation, which works on all workloads
        [Fact]
        public void GetTypeDescriptor_NullInstanceWithParent_ThrowsArgumentNullException()
        {
            var parentStub = new Stubs.TypeDescriptionProvider();
            parentStub.Strict();
            var provider = new SubTypeDescriptionProvider(parentStub.Object);
            AssertExtensions.Throws<ArgumentNullException>("instance", () => provider.GetTypeDescriptor((object)null));
        }

        [Theory]
        [InlineData(typeof(int))]
        public void IsSupportedType_InvokeWithoutParent_ReturnsTrue(Type type)
        {
            var provider = new SubTypeDescriptionProvider();
            Assert.True(provider.IsSupportedType(type));

            // Call again.
            Assert.True(provider.IsSupportedType(type));
        }

        // KnockOff uses source generation, which works on all workloads
        [Theory]
        [InlineData(typeof(int), true)]
        [InlineData(typeof(int), false)]
        public void IsSupportedType_InvokeWithParent_ReturnsExpected(Type type, bool result)
        {
            var parentStub = new Stubs.TypeDescriptionProvider();
            parentStub.Strict();
            parentStub.IsSupportedType.When(type).Return(result).Verifiable();
            var provider = new SubTypeDescriptionProvider(parentStub.Object);
            Assert.Equal(result, provider.IsSupportedType(type));
            parentStub.IsSupportedType.Verify(Called.Once);

            // Call again.
            Assert.Equal(result, provider.IsSupportedType(type));
            parentStub.IsSupportedType.Verify(Called.Exactly(2));
        }

        [Fact]
        public void IsSupportedType_NullType_ThrowsArgumentNullException()
        {
            var provider = new SubTypeDescriptionProvider();
            AssertExtensions.Throws<ArgumentNullException>("type", () => provider.IsSupportedType(null));
        }

        // KnockOff uses source generation, which works on all workloads
        [Fact]
        public void IsSupportedType_NullTypeWithParent_ThrowsArgumentNullException()
        {
            var parentStub = new Stubs.TypeDescriptionProvider();
            parentStub.Strict();
            var provider = new SubTypeDescriptionProvider(parentStub.Object);
            AssertExtensions.Throws<ArgumentNullException>("type", () => provider.IsSupportedType(null));
        }

        private class SubTypeDescriptionProvider : TypeDescriptionProvider
        {
            public SubTypeDescriptionProvider() : base()
            {
            }

            public SubTypeDescriptionProvider(TypeDescriptionProvider parent) : base(parent)
            {
            }

            public new IExtenderProvider[] GetExtenderProviders(object instance) => base.GetExtenderProviders(instance);
        }
    }
}
